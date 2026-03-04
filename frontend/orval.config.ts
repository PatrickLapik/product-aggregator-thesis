import { existsSync } from 'fs';
import { defineConfig } from 'orval';
import { loadEnvFile } from 'process';

if (existsSync('.env')) {
  loadEnvFile('.env');
}

const openApiSpec = process.env.BACKEND_OPENAPI_SPEC ?? '';
const backendBaseUrl = process.env.BACKEND_BASE_URL ?? '';

export default defineConfig({
  aggregator: {
    output: {
      mode: 'tags-split',
      client: 'react-query',
      target: 'src/api/aggregator.ts',
      schemas: 'src/api/model',
      baseUrl: backendBaseUrl,
      override: {
        query: {
          options : {
               
          },
          useQuery: true,
          useSuspenseQuery: true,
        },
      },

    },
    input: {
      target: openApiSpec,
    },
  },
});
