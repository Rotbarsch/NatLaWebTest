# ![Icon](./icon64.png) NatLaWebTest

*Natural Language Web UI Testing Framework*

## Mission Statement
This project simplifies Web UI testing by letting you describe browser interactions and assertions in natural language Gherkin scenarios.
It is powered by [Reqnroll](https://github.com/reqnroll/Reqnroll), [Playwright](https://playwright.dev/), and NUnit, making tests easy to read, maintain, and share with both technical and non-technical stakeholders.

It also uses the shared bindings from [Rotbarsch.Reqnroll.BaseBindings](https://github.com/Rotbarsch/Rotbarsch.Reqnroll.BaseBindings) for variables and common assertions. See that project for more information about variables and shared functionality.

**TL;DR: A set of Reqnroll bindings for writing Playwright-based Web UI tests in natural language.**

## Minimal Usage Example
```gherkin
Feature: Basic browser test

Scenario: Navigate and verify a page
    Given the browser is prepared
    When the browser navigates to 'https://example.com'
    Then the element 'h1' exists
    And the element 'h1' is visible
```

See the [NatLaWebTest.Demo project](./NatLaWebTest.Demo) for more examples and the full listing of [implemented bindings](https://github.com/Rotbarsch/NatLaWebTest/wiki/Bindings).
The common bindings for variables and assertions are documented in the [Rotbarsch.Reqnroll.BaseBindings wiki](https://github.com/Rotbarsch/Rotbarsch.Reqnroll.BaseBindings/wiki/Bindings).

## Advantages of using NatLaWebTest
- **Natural Language**: Write browser tests in readable Gherkin scenarios that are accessible to non-technical team members.
- **Version control compatible**: Store test scenarios and browser configuration in standard text and JSON files.
- **Playwright powered**: Use Playwright browser automation with Chromium.
- **Readable assertions**: Check element existence, visibility, checked state, enabled state, attributes, CSS classes, and inner text.
- **Element interactions**: Navigate pages, click elements, and use left, middle, right, double, and modifier-key click combinations.
- **Flexible browser setup**: Launch a Playwright-bundled browser, launch an installed browser, or connect to an existing browser through CDP.
- **Integration with Reqnroll**: Use Reqnroll IDE integrations, NUnit test runners, test explorers, and standard .NET tooling.
- **Ready for AI**: The natural-language scenarios are well suited for AI-assisted test generation and analysis.

## Getting Started
NatLaWebTest provides a project template. Install and use it as follows:

```shell
dotnet new install NatLaWebTest.Template
dotnet new natlawebtest -n MyTestProject
```

This creates a test project with the required dependencies and a sample scenario.
Check that it works correctly with:

```shell
dotnet test
```

Then add feature files to the `Features` folder and start writing your own browser tests.

## Browser Configuration
Browser settings are read from `rotbarsch.reqnroll.json`. The following example launches the Playwright-bundled Chromium browser:

```json
{
  "browserType": "Chromium",
  "browserMode": "LaunchBundled"
}
```

The available browser modes are:

- `LaunchBundled` - Launch the Chromium browser bundled with Playwright.
- `LaunchInstalled` - Launch an installed browser. Set `browserExecutablePath` to the browser executable.
- `Connect` - Connect to an existing browser over Chrome DevTools Protocol. Set `cdpEndpointUrl` to the browser endpoint.

Additional settings include:

```json
{
  "browserType": "Chromium",
  "browserMode": "LaunchInstalled",
  "browserExecutablePath": "C:/Program Files/Google/Chrome/Application/chrome.exe",
  "browserArguments": [ "--disable-gpu" ],
  "defaultExpectTimeout": 5000,
  "defaultExpectToPassTimeout": 30000
}
```

Do not configure both `browserExecutablePath` and `cdpEndpointUrl` at the same time. `LaunchInstalled` requires `browserExecutablePath`, and `Connect` requires `cdpEndpointUrl`.

### Additional configuration files
Environment-specific settings can be loaded with `additionalConfigurationFiles`. Files are loaded and merged in order, and the last value for a setting wins.

```json
{
  "browserType": "Chromium",
  "browserMode": "LaunchBundled",
  "additionalConfigurationFiles": [
    "./rotbarsch.reqnroll.Development.json"
  ]
}
```

Keep secrets and machine-specific overrides in an additional configuration file that is excluded from source control.

## Implemented Bindings

### Browser setup and navigation
- Prepare the browser with `Given the browser is prepared`.
- Navigate with `When the browser navigates to '(.*)'`.
- Store the current URL or page title in a variable.

### Element interactions
- Click an element with `When the element '(.*)' is '(.*)'`.
- Supported click descriptions include `LEFT CLICKED`, `RIGHT DOUBLE CLICKED`, `MIDDLE CLICKED`, and modifier combinations such as `ALT + SHIFT + RIGHT DOUBLE CLICKED`.
- Click syntax is case-insensitive.

### Element assertions
Use `Then` steps to assert whether an element:
- exists or does not exist;
- is visible or is not visible;
- is checked or is not checked;
- is enabled or is not enabled;
- has or does not have an attribute;
- has or does not have a CSS class;
- has or does not have specified inner text.

Example:

```gherkin
Then the element '#submitButton' exists
And the element '#submitButton' is enabled
And the element '#submitButton' has inner text 'Submit'
When the element '#submitButton' is 'LEFT CLICKED'
```

CSS selectors and Playwright locator selectors are accepted as element selectors.

## Variables
NatLaWebTest uses the shared variable system provided by [Rotbarsch.Reqnroll.BaseBindings](https://github.com/Rotbarsch/Rotbarsch.Reqnroll.BaseBindings).
Variables in parameters, indicated by single quotes in binding expressions, use the `$(variableName)` syntax.

For example:

```gherkin
Given the browser is prepared
When the browser navigates to '$(testPage)'
When the title of the current page is stored in variable 'currentTitle'
Then the value of variable 'currentTitle' equals 'HTML Input Playground'
```

Global variables can be defined in the configuration files and are available throughout test execution:

```json
{
  "globalVariables": [
    {
      "name": "testPage",
      "value": "C:/path/to/testpage.html"
    }
  ]
}
```

Variables can also be stored or extracted during a scenario and nested variables can be resolved recursively. Refer to the [common bindings documentation](https://github.com/Rotbarsch/Rotbarsch.Reqnroll.BaseBindings/wiki/Bindings) for the complete variable API.

## Running Tests
NatLaWebTest currently supports NUnit. Run tests with the .NET CLI:

```shell
dotnet test
```

Tests can also be run from the built-in Visual Studio Test Explorer or by any test runner that supports NUnit and Reqnroll.

## Recommended Workflow

### Using Reqnroll IDE integrations
For the best editing experience, use a Reqnroll IDE integration for syntax highlighting, step navigation, and test execution:

- [Visual Studio extension](https://docs.reqnroll.net/latest/installation/setup-ide.html#setup-visual-studio)
- [Visual Studio Code extension](https://docs.reqnroll.net/latest/installation/setup-ide.html#setup-visual-studio-code)
- [JetBrains Rider extension](https://docs.reqnroll.net/latest/installation/setup-ide.html#setup-rider)
- [Rotbarsch Reqnroll VS Code extension](https://github.com/Rotbarsch/RotbarschReqnroll-vscode)

The VS Code extension was created with NatLaWebTest in mind, while still supporting any Reqnroll-based test suite.

### Using AI agents to generate tests
Because NatLaWebTest scenarios use natural language, they are well suited to AI-assisted test generation and analysis.
Provide an AI coding agent with the [Bindings documentation](https://github.com/Rotbarsch/NatLaWebTest/wiki/Bindings), the generated `NatLaWebTest.Bindings.xml` documentation, or this repository so it can discover the available Gherkin steps.

## License
This project is licensed under the MIT License. See the [LICENSE](./LICENSE) file for details.

### Third-Party Dependencies
Information about the licenses of dependencies can be found in [THIRD-PARTY-NOTICES.txt](./THIRD-PARTY-NOTICES.txt).