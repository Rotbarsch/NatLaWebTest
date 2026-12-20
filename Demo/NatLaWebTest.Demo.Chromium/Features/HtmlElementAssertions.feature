Feature: HTML element assertions

Background:
	Given the browser is prepared
	When the browser navigates to '$(testPage)'

Scenario: Assertions
	# exists
	Then the element '#textInput' exists
	And the element '#missingElement' does not exist

	# visibility
	And the element '#actionButton' is visible
	And the element '#hiddenElement' is not visible

	# checked
	And the element 'input[name="radioChoice"][value="Alpha"]' is checked
	And the element '#checkInput' is not checked

	# enabled
	And the element '#actionButton' is enabled
	And the element '#disabledButton' is not enabled

	# attribute
	And the element '#demoForm' has attribute 'id'
	And the element '#demoForm' does not have attribute 'disabled'

	# class
	And the element '#demoForm' has class 'grid'
	And the element '#textState' has class 'state'
	And the element '#textState' has class 'changed'
	And the element '#textState' does not have class 'stat'
	And the element '#demoForm' does not have class 'nonexistant-class'

Scenario: Element focus assertions
	When the element '#focusInput' is focused
	Then the element '#focusInput' is focused
	And the element '#textInput' is not focused
	When the element '#textInput' is focused
	Then the element '#textInput' is focused
	And the element '#focusInput' is not focused
