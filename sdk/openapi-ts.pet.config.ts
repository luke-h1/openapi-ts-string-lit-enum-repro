import { defineConfig } from '@hey-api/openapi-ts';
import commonConfig from './openapi-ts.common.config';

export default defineConfig({
  input:
    'http://localhost:3005/swagger/v1/swagger.yaml',
  ...commonConfig('pet'),
});
