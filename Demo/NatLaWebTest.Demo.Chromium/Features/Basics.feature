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

Scenario: Close the current page and switch to a remaining page
	When the following JavaScript is executed:
		"""
		const second = window.open('about:blank');
		second.document.title = 'Second page';
		const third = window.open('about:blank');
		third.document.title = 'Third page';
		"""
	And the browser switches to page with title 'Second page'
	And the browser closes the current page
	And the title of the current page is stored in variable 'currentTitle'
	Then the value of variable 'currentTitle' equals 'HTML Input Playground'
	When the browser switches to page at index 1
	And the title of the current page is stored in variable 'currentTitle'
	Then the value of variable 'currentTitle' equals 'Third page'
	When the browser closes the current page
	And the title of the current page is stored in variable 'currentTitle'
	Then the value of variable 'currentTitle' equals 'HTML Input Playground'

Scenario: Switch element locator context between the main frame and an iframe
	Then the element '#testFrame' exists
	And the element '#frameInput' does not exist
	And the element '#textInput' exists
	When the context switches to iframe '#testFrame'
	Then the element '#frameInput' exists
	And the element '#frameState' has inner text 'Iframe context'
	And the element '#textInput' does not exist
	When the context switches to the main frame
	Then the element '#textInput' exists
	And the element '#frameInput' does not exist

Scenario: Reload the current page
	When the following JavaScript is executed:
		"""
		document.title = 'Changed title';
		"""
	And the title of the current page is stored in variable 'changedTitle'
	Then the value of variable 'changedTitle' equals 'Changed title'
	When the browser reloads the current page
	And the title of the current page is stored in variable 'reloadedTitle'
	Then the value of variable 'reloadedTitle' equals 'HTML Input Playground'

Scenario: Navigate forward and backward through browser history
	When the browser navigates to '$(testPage)?history=next'
	And the URL of the current page is stored in variable 'forwardEntryUrl'
	Then the value of variable 'forwardEntryUrl' contains 'history=next'
	When the previous history entry is navigated to
	And the URL of the current page is stored in variable 'previousEntryUrl'
	Then the value of variable 'previousEntryUrl' contains 'testpage.html'
	When the next history entry is navigated to
	And the URL of the current page is stored in variable 'nextEntryUrl'
	Then the value of variable 'nextEntryUrl' contains 'history=next'

@notWebView
Scenario: Set viewport size
	When the viewport of the current page is set to a width of '800' pixels and height of '600' pixels
	Then the element '#viewportState' has inner text '800x600'

@notWebView
Scenario: Store and change page dimensions and scroll position
	When the viewport of the current page is set to a width of '800' pixels and height of '600' pixels
	When the page width is stored in variable 'pageWidth'
	And the page height is stored in variable 'pageHeight'
	Then the value of variable 'pageWidth' equals '800'
	And the value of variable 'pageHeight' equals '600'
	When the current page is scrolled to coordinates '100';'200'
	And the horizontal scroll position of the current page is stored in variable 'horizontalScroll'
	And the vertical scroll position of the current page is stored in variable 'verticalScroll'
	Then the value of variable 'horizontalScroll' equals '100'
	And the value of variable 'verticalScroll' equals '200'
	When the current page is scrolled by '50' pixels horizontally
	And the current page is scrolled by '25' pixels vertically
	And the horizontal scroll position of the current page is stored in variable 'horizontalScrollAfterRelative'
	And the vertical scroll position of the current page is stored in variable 'verticalScrollAfterRelative'
	Then the value of variable 'horizontalScrollAfterRelative' equals '150'
	And the value of variable 'verticalScrollAfterRelative' equals '225'

# Firefox applies a newly granted permission to a freshly loaded document.
@notWebView
Scenario: Set device location
	When the following permissions are granted for origin '$(testPageOrigin)':
		| Permission Name |
		| geolocation     |
	When the browser reloads the current page
	When the location of the device is set to latitude '52.5208' and longitude '13.4050'
	When the element '#requestLocationButton' is 'LEFT CLICKED'
	Then the element '#locationState' has inner text '52.5208,13.4050'

# Chromium and Firefox can query the reset permission state directly. WebKit's query
# rejects with NotSupportedError after revocation, so it uses the scenario below.
@notWebView
@notWebKit
Scenario: Grant and revoke device permissions and verify prompt state
	When the following permissions are granted for origin '$(testPageOrigin)':
		| Permission Name |
		| geolocation     |
	When the browser reloads the current page
	When the element '#queryPermissionButton' is 'LEFT CLICKED'
	Then the element '#permissionsState' has inner text 'granted'
	When all permissions are revoked
	And the element '#queryPermissionButton' is 'LEFT CLICKED'
	Then the element '#permissionsState' has inner text 'prompt'

# WebKit uses a localhost origin and may retain geolocation access in the existing
# document. Verify access before revocation, then request it in a fresh document;
# error:1 is the Geolocation API's PERMISSION_DENIED result.
@notWebView
@webKitOnly
Scenario: Revoking geolocation permission denies access in a fresh document
	When the following permissions are granted for origin '$(testPageOrigin)':
		| Permission Name |
		| geolocation     |
	When the location of the device is set to latitude '52.5208' and longitude '13.4050'
	And the element '#requestLocationButton' is 'LEFT CLICKED'
	Then the element '#locationState' has inner text '52.5208,13.4050'
	When all permissions are revoked
	And the browser navigates to '$(testPage)?afterRevoke=1'
	And the element '#requestLocationButton' is 'LEFT CLICKED'
	Then the element '#locationState' has inner text 'error:1'
