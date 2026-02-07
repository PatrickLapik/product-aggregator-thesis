import { defineConfig } from 'orval';
import { loadEnvFile } from 'process';

loadEnvFile('.env');

const openApiSpecUrl = process.env.BACKEND_OPENAPI_SPEC_URL ?? '';

export default defineConfig({
  aggregator: {
    output: {
      mode: 'tags-split',
    client: 'react-query',
      target: 'src/api/aggregator.ts',
      schemas: 'src/api/model',
    },
    input: {
      target: openApiSpecUrl,
    },
  },
});
