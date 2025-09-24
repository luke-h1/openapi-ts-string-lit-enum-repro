import { UserConfig } from '@hey-api/openapi-ts';

export default function commonConfig(
  api: 'pet'
): Omit<UserConfig, 'input'> {
  return {
    output: {
      path: `src/api/${api}`,
      lint: 'eslint',
      format: 'prettier',
      case: 'camelCase',
      clean: true,
      indexFile: false,
      tsConfigPath: './tsconfig.json',
    },
    plugins: [
      '@hey-api/schemas',
      '@hey-api/client-fetch',
      {
        name: 'zod',
        exportFromIndex: true,
      },
    ],
  };
}
