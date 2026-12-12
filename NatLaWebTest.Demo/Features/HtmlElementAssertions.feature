Feature: HTML element assertions

Background:
	Given the browser is prepared
	When the browser navigates to '$(testPage)'

Scenario: An existing element exists
	Then the element '#textInput' exists

Scenario: A missing element does not exist
	Then the element '#missingElement' does not exist

Scenario: A visible element is visible
	Then the element '#actionButton' is visible

Scenario: A hidden element is not visible
	Then the element '#hiddenElement' is not visible

Scenario: A checked radio button is checked
	Then the element 'input[name="radioChoice"][value="Alpha"]' is checked

Scenario: An unchecked checkbox is not checked
	Then the element '#checkInput' is not checked

Scenario: An enabled button is enabled
	Then the element '#actionButton' is enabled

Scenario: A disabled button is not enabled
	Then the element '#disabledButton' is not enabled
