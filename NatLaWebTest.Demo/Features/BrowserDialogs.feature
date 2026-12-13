Feature: Browser dialogs

Background:
	Given the browser is prepared
	When the browser navigates to '$(testPage)'

Scenario: Accept an alert dialog
	When the element '#alertDialogButton' is 'LEFT CLICKED'
	Then a browser dialog opened
	And the browser dialog is of type 'Alert'
	When the message of the browser dialog is stored in variable 'dialogMessage'
	Then the value of variable 'dialogMessage' equals 'Test alert message'
	When the browser dialog is accepted
	Then no browser dialog opened

Scenario: Accept an alert created without an explicit click
	When the following JavaScript is executed:
		"""
		alert('Script alert message');
		"""
	Then a browser dialog opened
	And the browser dialog is of type 'Alert'
	When the message of the browser dialog is stored in variable 'dialogMessage'
	Then the value of variable 'dialogMessage' equals 'Script alert message'
	When the browser dialog is accepted
	Then no browser dialog opened

Scenario: Dismiss a confirm dialog
	When the element '#confirmDialogButton' is 'LEFT CLICKED'
	Then a browser dialog opened
	And the browser dialog is of type 'Confirm'
	When the message of the browser dialog is stored in variable 'dialogMessage'
	Then the value of variable 'dialogMessage' equals 'Test confirm message'
	When the browser dialog is dismissed
	Then no browser dialog opened

Scenario: Accept a prompt created by a timer
	When the element '#timedPromptDialogButton' is 'LEFT CLICKED'
	Then a browser dialog opened
	And the browser dialog is of type 'Prompt'
	When the message of the browser dialog is stored in variable 'dialogMessage'
	Then the value of variable 'dialogMessage' equals 'Timed prompt message'
	When the browser dialog is accepted with input 'Timed input'
	Then no browser dialog opened

Scenario: Accept a prompt dialog with input
	When the element '#promptDialogButton' is 'LEFT CLICKED'
	Then a browser dialog opened
	And the browser dialog is of type 'Prompt'
	When the message of the browser dialog is stored in variable 'dialogMessage'
	Then the value of variable 'dialogMessage' equals 'Test prompt message'
	When the browser dialog is accepted with input 'Prompt input'
	Then no browser dialog opened

Scenario: Accept a before-unload dialog
	When the element '#beforeUnloadDialogButton' is 'LEFT CLICKED'
	Then a browser dialog opened
	And the browser dialog is of type 'BeforeUnload'
	When the browser dialog is accepted
	Then no browser dialog opened
