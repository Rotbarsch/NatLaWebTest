Feature: Basic Tests

Background:
	Given the browser is prepared
	When the browser navigates to '$(testPage)'

Scenario: Playwright Bindings
	# URL
	When the URL of the current page is stored in variable 'currentUrl'
	Then the value of variable 'currentUrl' contains 'testpage.html'	
	# Title
	When the title of the current page is stored in variable 'currentTitle'
	Then the value of variable 'currentTitle' equals 'HTML Input Playground'

Scenario: Switch between open pages by title and index
	When the following JavaScript is executed:
		"""
		const popup = window.open('about:blank');
		popup.document.title = 'Second page';
		"""
	When the browser switches to page with title 'Second page'
	When the title of the current page is stored in variable 'currentTitle'
	Then the value of variable 'currentTitle' equals 'Second page'
	When the browser switches to page at index 0
	When the title of the current page is stored in variable 'currentTitle'
	Then the value of variable 'currentTitle' equals 'HTML Input Playground'

@notWebView
Scenario: Set viewport size
	When the viewport of the current page is set to a width of '800' pixels and height of '600' pixels
	Then the element '#viewportState' has inner text '800x600'

@notWebView
Scenario: Set device location
	When the following permissions are granted for origin '$(testPageOrigin)':
		| Permission Name |
		| geolocation     |
	When the location of the device is set to latitude '52.5208' and longitude '13.4050'
	When the element '#requestLocationButton' is 'LEFT CLICKED'
	Then the element '#locationState' has inner text '52.5208,13.4050'

@notWebView
Scenario: Grant and revoke device permissions
	When the following permissions are granted for origin '$(testPageOrigin)':
		| Permission Name |
		| geolocation     |
	When the element '#queryPermissionButton' is 'LEFT CLICKED'
	Then the element '#permissionsState' has inner text 'granted'
	When all permissions are revoked
	And the element '#queryPermissionButton' is 'LEFT CLICKED'
	Then the element '#permissionsState' has inner text 'prompt'
