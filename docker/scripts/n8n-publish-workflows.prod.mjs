import { execSync } from "child_process";
import { readFileSync, writeFileSync, rmSync } from "fs";

const Color = {
  reset: "\x1b[0m",
  bold: "\x1b[1m",
  dim: "\x1b[2m",
  red: "\x1b[31m",
  green: "\x1b[32m",
  yellow: "\x1b[33m",
  blue: "\x1b[34m",
  magenta: "\x1b[35m",
  cyan: "\x1b[36m",
  white: "\x1b[37m",
  gray: "\x1b[90m",
};

const log = {
  info: (msg) => console.log(`${Color.cyan}ℹ${Color.reset} ${msg}`),
  success: (msg) => console.log(`${Color.green}✔${Color.reset} ${msg}`),
  warn: (msg) => console.log(`${Color.yellow}⚠${Color.reset} ${msg}`),
  error: (msg) => console.error(`${Color.red}✖${Color.reset} ${msg}`),
  step: (msg) => console.log(`${Color.blue}→${Color.reset} ${msg}`),
  detail: (msg) => console.log(`${Color.gray}  ${msg}${Color.reset}`),
  section: (title) =>
    console.log(
      `\n${Color.bold}${Color.magenta}── ${title} ${"─".repeat(Math.max(0, 60 - title.length))}${Color.reset}\n`,
    ),
};

const API_URL = "http://n8n:5678/api/v1";
const HEALTH_URL = "http://n8n:5678/healthz";
const WORKFLOWS_DIR = "/home/node/n8n-scrapers";
const RABBITMQ_WORKFLOW_NAME = "Publish To RabbitMQ";
const RABBITMQ_CREDENTIAL_NAME = "RabbitMQ Credentials";
const RABBITMQ_WORKFLOW_ID = "b8630d83-e161-46ef-97ca-63b0ee58ac23";

const WHITELISTED_WORKFLOWS = (process.env.N8N_WHITELISTED_WORKFLOWS || "")
  .split(",")
  .map((s) => s.trim())
  .filter(Boolean);

const apiHeaders = { "X-N8N-API-KEY": process.env.N8N_API_KEY };
const jsonHeaders = { ...apiHeaders, "Content-Type": "application/json" };

async function apiFetch(url, options = {}) {
  const res = await fetch(url, options);

  if (!res.ok) {
    const body = await res.text();
    const method = options.method ?? "GET";
    throw new Error(
      `${method} ${url} failed (${res.status} ${res.statusText}): ${body}`,
    );
  }

  return res;
}

async function waitUntilReady() {
  while (true) {
    try {
      const res = await fetch(HEALTH_URL);
      if (res.ok) return;
    } catch {}

    log.info("Waiting for n8n...");
    await new Promise((r) => setTimeout(r, 2000));
  }
}

async function fetchAllWorkflows() {
  const res = await apiFetch(`${API_URL}/workflows`, { headers: apiHeaders });
  const { data } = await res.json();
  return data ?? [];
}

async function deleteWorkflow(id) {
  log.step(`Deleting workflow ${Color.dim}${id}${Color.reset}`);
  await apiFetch(`${API_URL}/workflows/${id}`, {
    method: "DELETE",
    headers: apiHeaders,
  });
}

async function fetchAllCredentials() {
  const res = await apiFetch(`${API_URL}/credentials`, { headers: apiHeaders });
  const { data } = await res.json();
  return data ?? [];
}

async function createCredential(body) {
  const res = await apiFetch(`${API_URL}/credentials`, {
    method: "POST",
    headers: jsonHeaders,
    body: JSON.stringify(body),
  });

  return await res.json();
}

async function activateWorkFlow(id) {
  await apiFetch(`${API_URL}/workflows/${id}/activate`, {
    headers: apiHeaders,
    method: "POST",
  });
}

function sanitize(workflow) {
  const clean = {
    id: workflow.id,
    name: workflow.name,
    nodes: workflow.nodes,
    connections: workflow.connections,
    settings: workflow.settings,
  };

  for (const node of clean.nodes ?? []) {
    delete node.credentials;
  }

  return clean;
}

function patchExecuteWorkflowReferences(workflow, targetWorkflowId) {
  for (const node of workflow.nodes ?? []) {
    const ref = node.parameters?.workflowId;
    if (
      node.type === "n8n-nodes-base.executeWorkflow" &&
      node.name === RABBITMQ_WORKFLOW_ID
    ) {
      log.detail(`Linking node "${node.name}" → workflow ${targetWorkflowId}`);
      ref.value = targetWorkflowId;
      ref.cachedResultUrl = `/workflow/${targetWorkflowId}`;
    }
  }

  return workflow;
}

function patchRabbitMqCredentials(workflow, credentialId) {
  for (const node of workflow.nodes ?? []) {
    if (node.type === "n8n-nodes-base.rabbitmq") {
      log.detail(`Linking node "${node.name}" → credential ${credentialId}`);
      node.credentials = {
        rabbitmq: { id: credentialId, name: RABBITMQ_CREDENTIAL_NAME },
      };
    }
  }

  return workflow;
}

function prepareWorkflow(name, patches = []) {
  const srcPath = `${WORKFLOWS_DIR}/${name}.json`;
  let workflow = sanitize(JSON.parse(readFileSync(srcPath, "utf-8")));

  for (const patch of patches) {
    workflow = patch(workflow);
  }

  return workflow;
}

function importFromFile(name, patches = []) {
  const tmpPath = `/tmp/${name}.json`;
  log.step(`Importing ${Color.bold}"${name}"${Color.reset}`);

  try {
    const workflow = prepareWorkflow(name, patches);
    writeFileSync(tmpPath, JSON.stringify(workflow, null, 2));
    execSync(`n8n import:workflow --input="${tmpPath}"`, { stdio: "inherit" });
  } finally {
    rmSync(tmpPath, { force: true });
  }
}

async function updateWorkflow(id, workflow) {
  log.step(`Updating workflow ${Color.dim}${id}${Color.reset}`);
  const { id: _id, ...body } = workflow;
  const res = await apiFetch(`${API_URL}/workflows/${id}`, {
    method: "PUT",
    headers: jsonHeaders,
    body: JSON.stringify(body),
  });

  return await res.json();
}

async function ensureRabbitMqCredentials() {
  const credentials = await fetchAllCredentials();

  const existing = credentials.find((c) => c.name === RABBITMQ_CREDENTIAL_NAME);

  if (existing) {
    log.info(
      `RabbitMQ credentials already exist ${Color.dim}(id: ${existing.id})${Color.reset}`,
    );
    return existing.id;
  }

  const created = await createCredential({
    name: RABBITMQ_CREDENTIAL_NAME,
    type: "rabbitmq",
    data: {
      hostname: process.env.RABBIT_MQ_HOST,
      port: Number(process.env.RABBIT_MQ_PORT) || 5672,
      username: process.env.RABBIT_MQ_USER,
      password: process.env.RABBIT_MQ_PASSWORD,
      vhost: "/",
      ssl: false,
    },
  });

  if (created) {
    log.success(
      `RabbitMQ credentials created ${Color.dim}(id: ${created.id})${Color.reset}`,
    );
    return created.id;
  }

  return null;
}

async function main() {
  await waitUntilReady();
  log.success("n8n is ready.");

  log.section("RabbitMQ credentials");
  const credentialId = await ensureRabbitMqCredentials();

  log.section("RabbitMQ workflow");
  const allWorkflows = await fetchAllWorkflows();
  const existingRmq = allWorkflows.find(
    (wf) => wf.name === RABBITMQ_WORKFLOW_NAME,
  );

  if (existingRmq) await deleteWorkflow(existingRmq.id);

  importFromFile(RABBITMQ_WORKFLOW_NAME, [
    (wf) => (credentialId ? patchRabbitMqCredentials(wf, credentialId) : wf),
  ]);

  const refreshedWorkflows = await fetchAllWorkflows();
  const rabbitmqWorkflowId = refreshedWorkflows.find(
    (wf) => wf.name === RABBITMQ_WORKFLOW_NAME,
  )?.id;

  if (rabbitmqWorkflowId) {
    await activateWorkFlow(rabbitmqWorkflowId);
  }

  log.section(
    `Syncing ${WHITELISTED_WORKFLOWS.length} whitelisted workflows`,
  );

  const patches = [
    (wf) =>
      rabbitmqWorkflowId
        ? patchExecuteWorkflowReferences(wf, rabbitmqWorkflowId)
        : wf,
  ];

  for (const name of WHITELISTED_WORKFLOWS) {
    try {
      const existing = refreshedWorkflows.find((wf) => wf.name === name);

      if (existing) {
        const workflow = prepareWorkflow(name, patches);
        await updateWorkflow(existing.id, workflow);
      } else {
        importFromFile(name, patches);
      }
    } catch (err) {
      log.error(`Failed to sync "${name}": ${err.message}`);
    }
  }

  log.section("Activating workflows");

  const freshWorkflows = await fetchAllWorkflows();
  for (const { id } of freshWorkflows.filter((wf) =>
    WHITELISTED_WORKFLOWS.includes(wf.name),
  )) {
    await activateWorkFlow(id);
  }

  log.success("All workflows deployed and activated!");
}

main().catch((err) => {
  log.error(err.message);
  process.exit(1);
});
