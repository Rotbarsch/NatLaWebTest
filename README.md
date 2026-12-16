# ![Icon](https://github.com/Rotbarsch/NatLaWebTest/raw/main/icon64.png) NatLaWebTest

*Natural Language Web UI Testing Framework*

## Mission Statement
This project simplifies Web UI testing by letting you describe browser interactions and assertions in natural language Gherkin scenarios.
It is powered by [Reqnroll](https://github.com/reqnroll/Reqnroll), [Playwright](https://playwright.dev/), and NUnit, making tests easy to read, maintain, and share with both technical and non-technical stakeholders.

It also uses the shared bindings from [Rotbarsch.Reqnroll.BaseBindings](https://github.com/Rotbarsch/Rotbarsch.Reqnroll.BaseBindings) for variables and common assertions. See that project for more information about variables and shared functionality.

**TL;DR: A set of Reqnroll bindings for writing Playwright-based Web UI tests in natural language.**

## Supported Scenarios

| |Chromium|WebKit|Firefox|
|---|---|---|---|
|Connect|yes|no|no|
|LaunchBundled|yes|yes|yes|
|LaunchInstalled|yes|no|yes*|

* no guarantee that all features work with installed browsers; use the Playwright-bundled browser for best compatibility.

## Minimal Usage Example
```gherkin
Feature: Basic browser test

Scenario: Navigate and verify a page
    Given the browser is prepared
    When the browser navigates to 'https://example.com'
    Then the element 'h1' exists
    And the element 'h1' is visible
```

See the [Demo projects](./Demo) for more examples and the full listing of [implemented bindings](https://github.com/Rotbarsch/NatLaWebTest/wiki/Bindings).
The common bindings for variables and assertions are documented in the [Rotbarsch.Reqnroll.BaseBindings wiki](https://github.com/Rotbarsch/Rotbarsch.Reqnroll.BaseBindings/wiki/Bindings).

When a site opens multiple pages, switch between the open pages by their exact title or their zero-based index (in page creation order):

```gherkin
When the browser switches to page with title 'Checkout'
When the browser switches to page at index 0
```

A title must identify exactly one open page; use an index if multiple pages share a title.

Checkout the [Wiki](https://github.com/Rotbarsch/NatLaWebTest/wiki) for more information about specific browsers and more required reading.

## Advantages of using NatLaWebTest
- **Natural Language**: Write browser tests in readable Gherkin scenarios that are accessible to non-technical team members.
- **Version control compatible**: Store test scenarios and browser configuration in standard text and JSON files.
- **Playwright powered**: Use Playwright browser automation with Chromium or WebKit.
- **Readable assertions**: Check element existence, visibility, checked state, enabled state, attributes, CSS classes, and inner text.
- **Element interactions**: Navigate pages, click elements, and use left, middle, right, double, and modifier-key click combinations.
- **Flexible browser setup**: Launch a Playwright-bundled browser, launch an installed browser, or connect to an existing browser through CDP.
- **Device emulation**: Configure Playwright device profiles, viewport, geolocation, permissions, locale, timezone, mobile mode, and color scheme.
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

The available browser types are:
- `Chromium` - The Chromium browser engine, used by Google Chrome and Microsoft Edge.
- `WebKit` - The WebKit browser engine, used by Safari.
- `Firefox` - The Gecko browser engine, used by Mozilla Firefox.

The available browser modes are:

- `LaunchBundled` - Launch the browser bundled with Playwright.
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
  "defaultExpectToPassTimeout": 30000,
  "actionDebounce": 250
}
```

`defaultExpectTimeout` sets the timeout for [Playwright web-first assertions](https://playwright.dev/dotnet/docs/test-assertions). 
`defaultExpectToPassTimeout` sets the timeout for [Playwright's `Expect.ToPassAsync`](https://playwright.dev/dotnet/docs/api/class-functionassertions#function-assertions-to-pass) retries.
`actionDebounce` is the delay in milliseconds applied before each Gherkin step executes. It can make test execution easier to follow while debugging or demoing; the default is `0` (no delay).

Do not configure both `browserExecutablePath` and `cdpEndpointUrl` at the same time. `LaunchInstalled` requires `browserExecutablePath`, and `Connect` requires `cdpEndpointUrl`.

### Device Emulation
Device emulation is configured with the optional `deviceEmulation` section. It is available in `LaunchBundled` and `LaunchInstalled` modes; settings are ignored when `browserMode` is `Connect`.

```json
{
  "browserType": "Chromium",
  "browserMode": "LaunchBundled",
  "deviceEmulation": {
    "deviceIdentifier": "Pixel 5",
    "viewPort": {
      "width": 393,
      "height": 851,
      "scaleFactor": 2
    },
    "permissions": {
      "origin": "https://example.com",
      "permissions": [ "geolocation", "notifications" ]
    },
    "geolocation": {
      "latitude": 52.5208,
      "longitude": 13.4050,
      "accuracy": 10
    },
    "offline": false,
    "javaScriptEnabled": true,
    "isMobile": true,
    "userAgent": "Example mobile browser",
    "locale": "de-DE",
    "timezoneId": "Europe/Berlin",
    "colorScheme": "Dark"
  }
}
```

Keep in mind that Playwright Device Identifiers have a property describing the browser engine, but it's ignored by NatLaWebTest. Use the browser type property in configuration JSON instead.

`deviceIdentifier` is the name of a device known to Playwright, such as `Pixel 5` or `iPhone 13`. It is applied first, and any explicitly set properties in the other `deviceEmulation` fields override the profile defaults.

The available device-emulation settings are:

- `deviceIdentifier` - Playwright device profile name.
- `viewPort` - Viewport `width`, `height`, and integer `scaleFactor`.
- `permissions` - Permission names and the origin to which they are granted.
- `geolocation` - Latitude, longitude, and optional accuracy in meters.
- `offline` - Whether the browser context is simulated as offline.
- `javaScriptEnabled` - Whether JavaScript is enabled. Defaults to `true`.
- `isMobile` - Whether the browser context treats the device as mobile.
- `userAgent` - Browser user-agent string.
- `locale` - Browser locale identifier, such as `de-DE`.
- `timezoneId` - IANA timezone identifier, such as `Europe/Berlin`.
- `colorScheme` - `Null`, `NoPreference`, `Light`, or `Dark`.

Geolocation requires the `geolocation` permission for the relevant origin. Playwright permission names include values such as `geolocation`, `notifications`, and `camera`.

Device emulation can also be changed during a scenario:

```gherkin
When the viewport of the current page is set to a width of '800' pixels and height of '600' pixels
When the location of the device is set to latitude '52.5208' and longitude '13.4050'
When the following permissions are granted for origin 'https://example.com':
    | Permission Name |
    | geolocation     |
When all permissions are revoked
```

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
