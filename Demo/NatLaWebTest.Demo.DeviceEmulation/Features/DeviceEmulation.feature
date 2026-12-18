Feature: Device emulation
	The project configuration emulates a 'Pixel 5' (deviceIdentifier) with explicit overrides for
	user agent, locale, time zone, color scheme, geolocation and permissions.

Background:
	Given the browser is prepared
	When the browser navigates to '$(testPage)'

Scenario: Device identifier provides the device viewport
	Then the element '#viewportState' has inner text '393x727'

Scenario: Device identifier provides the device pixel ratio
	Then the element '#pixelRatioState' has inner text '2.75'

Scenario: Device identifier enables touch input
	Then the element '#touchState' has inner text 'touch'
	And the element '#pointerState' has inner text 'coarse'
	And the element '#hoverState' has inner text 'no hover'

Scenario: Explicit user agent overrides the device user agent
	Then the element '#userAgentState' has inner text 'NatLaWebTest-DeviceEmulation/1.0'

Scenario: Locale is emulated
	Then the element '#languageState' has inner text 'de-DE'
	And the element '#numberFormatState' has inner text '1.234.567,891'

Scenario: Time zone is emulated
	Then the element '#timezoneState' has inner text 'Europe/Berlin'

Scenario: Color scheme is emulated
	Then the element '#colorSchemeState' has inner text 'dark'

Scenario: Device is online by default
	Then the element '#onlineState' has inner text 'online'

Scenario: Configured geolocation is reported to the page
	When the element '#requestLocationButton' is 'LEFT CLICKED'
	Then the element '#locationState' has inner text '48.1374,11.5755'

Scenario: Configured permissions are granted
	When the element '#queryPermissionButton' is 'LEFT CLICKED'
	Then the element '#permissionsState' has inner text 'granted'
