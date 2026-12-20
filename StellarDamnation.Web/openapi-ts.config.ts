import { defineConfig } from '@hey-api/openapi-ts';

export default defineConfig({
  input: './src/api/v1.json',
  output: {
    path: './src/api/generated',
    clean: true,
  },
});