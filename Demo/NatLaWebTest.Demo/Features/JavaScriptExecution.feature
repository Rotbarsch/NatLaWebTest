Feature: JavaScript execution

Background:
	Given the browser is prepared
	When the browser navigates to '$(testPage)'

Scenario: Execute JavaScript in the current page
	When the following JavaScript is executed:
		"""
		document.getElementById('textInput').value = 'Executed via JavaScript';
		document.getElementById('textInput').dispatchEvent(new Event('input', { bubbles: true }));
		"""
	Then the element '#textState' has inner text 'Executed via JavaScript'
