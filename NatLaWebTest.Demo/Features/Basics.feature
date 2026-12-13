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
