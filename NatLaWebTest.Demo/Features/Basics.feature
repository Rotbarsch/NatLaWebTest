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