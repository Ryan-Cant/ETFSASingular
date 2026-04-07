import tseslint from "@typescript-eslint/eslint-plugin";
import tsparser from "@typescript-eslint/parser";
import react from "eslint-plugin-react";
import reactHooks from "eslint-plugin-react-hooks";
import prettier from "eslint-config-prettier";
import globals from "globals";

export default [
  {
    ignores: ["build/**", "config/**/*.js", "node_modules/**", "craco.config.ts"],
  },
  {
    files: ["src/**/*.{ts,tsx}"],
    languageOptions: {
      parser: tsparser,
      parserOptions: {
        ecmaVersion: "latest",
        sourceType: "module",
        ecmaFeatures: { jsx: true },
        project: "./tsconfig.json",
      },
      globals: {
        ...globals.browser,
        ...globals.es2021,
      },
    },
    plugins: {
      "@typescript-eslint": tseslint,
      react,
      "react-hooks": reactHooks,
    },
    settings: {
      react: { version: "detect" },
    },
    rules: {
      // --- Matching previous TSLint rules ---

      // tslint:recommended equivalents (set to warn, matching defaultSeverity: warning)
      "no-var": "warn",
      "prefer-const": "warn",
      curly: "warn",
      "no-empty": "off", // was disabled in tslint
      "no-shadow": "off",
      "@typescript-eslint/no-shadow": "warn",

      // Member access — tslint had member-access as part of recommended
      "@typescript-eslint/explicit-member-accessibility": "off",

      // Disabled in tslint config
      "sort-imports": "off", // ordered-imports: false
      "sort-keys": "off", // object-literal-sort-keys: false
      "@typescript-eslint/member-ordering": "off", // member-ordering: false

      // max-classes-per-file: [true, 2]
      "max-classes-per-file": ["warn", 2],

      // variable-name: allow-leading-underscore, allow-pascal-case
      "@typescript-eslint/naming-convention": [
        "warn",
        {
          selector: "variable",
          format: ["camelCase", "PascalCase", "UPPER_CASE"],
          leadingUnderscore: "allow",
        },
      ],

      // jsx-boolean-value: false (disabled)
      "react/jsx-boolean-value": "off",
      // jsx-no-lambda: false (disabled)
      // (no ESLint equivalent needed — this was a perf concern no longer relevant)

      // React hooks rules
      "react-hooks/rules-of-hooks": "error",
      "react-hooks/exhaustive-deps": "warn",

      // React rules
      "react/jsx-self-closing-comp": "off",
      "react/react-in-jsx-scope": "off", // Not needed with React 17+ JSX transform

      // TypeScript-specific
      "@typescript-eslint/no-unused-vars": ["warn", { argsIgnorePattern: "^_" }],
      "@typescript-eslint/no-explicit-any": "off",
      "@typescript-eslint/no-non-null-assertion": "off",
      "@typescript-eslint/no-empty-function": "off",
      "@typescript-eslint/no-inferrable-types": "off",
    },
  },
  prettier,
];
