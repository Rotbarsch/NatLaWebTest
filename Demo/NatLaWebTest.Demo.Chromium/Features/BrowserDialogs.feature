Feature: Browser dialogs

Background:
	Given the browser is prepared
	When the browser navigates to '$(testPage)'

Scenario: Alert dialogs
	When an alert dialog appears, accept it
	And the element '#alertDialogButton' is 'LEFT CLICKED'
	And an alert dialog appears, dismiss it
	And the element '#alertDialogButton' is 'LEFT CLICKED'
	And an alert dialog appears, store its message in variable 'acceptedAlertMessage' and accept it
	And the element '#alertDialogButton' is 'LEFT CLICKED'
	Then the value of variable 'acceptedAlertMessage' equals 'Test alert message'
	When an alert dialog appears, store its message in variable 'dismissedAlertMessage' and dismiss it
	And the element '#alertDialogButton' is 'LEFT CLICKED'
	Then the value of variable 'dismissedAlertMessage' equals 'Test alert message'

Scenario: Confirm dialogs
	When a confirm dialog appears, accept it
	And the element '#confirmDialogButton' is 'LEFT CLICKED'
	And a confirm dialog appears, dismiss it
	And the element '#confirmDialogButton' is 'LEFT CLICKED'
	And a confirm dialog appears, store its message in variable 'acceptedConfirmMessage' and accept it
	And the element '#confirmDialogButton' is 'LEFT CLICKED'
	Then the value of variable 'acceptedConfirmMessage' equals 'Test confirm message'
	When a confirm dialog appears, store its message in variable 'dismissedConfirmMessage' and dismiss it
	And the element '#confirmDialogButton' is 'LEFT CLICKED'
	Then the value of variable 'dismissedConfirmMessage' equals 'Test confirm message'

Scenario: Prompt dialogs
	When a prompt dialog appears, accept it
	And the element '#promptDialogButton' is 'LEFT CLICKED'
	And a prompt dialog appears, dismiss it
	And the element '#promptDialogButton' is 'LEFT CLICKED'
	And a prompt dialog appears, store its message in variable 'acceptedPromptMessage' and accept it
	And the element '#promptDialogButton' is 'LEFT CLICKED'
	Then the value of variable 'acceptedPromptMessage' equals 'Test prompt message'
	When a prompt dialog appears, store its message in variable 'dismissedPromptMessage' and dismiss it
	And the element '#promptDialogButton' is 'LEFT CLICKED'
	Then the value of variable 'dismissedPromptMessage' equals 'Test prompt message'
	When a prompt dialog appears, accept it with the following text: 'Accepted prompt text'
	And the element '#promptDialogButton' is 'LEFT CLICKED'
	And a prompt dialog appears, accept it with the following text:
		"""
		Accepted prompt text from a doc string
		"""
	And the element '#timedPromptDialogButton' is 'LEFT CLICKED'
	And a prompt dialog appears, store its message in variable 'acceptedPromptInputMessage' and accept it with the following text: 'Accepted prompt input'
	And the element '#promptDialogButton' is 'LEFT CLICKED'
	Then the value of variable 'acceptedPromptInputMessage' equals 'Test prompt message'

Scenario: Before-unload dialogs
	When a beforeunload dialog appears, accept it
	And the element '#beforeUnloadDialogButton' is 'LEFT CLICKED'
	And a beforeunload dialog appears, dismiss it
	And the element '#beforeUnloadDialogButton' is 'LEFT CLICKED'
	And a beforeunload dialog appears, store its message in variable 'acceptedBeforeUnloadMessage' and accept it
	And the element '#beforeUnloadDialogButton' is 'LEFT CLICKED'
	Then the value of variable 'acceptedBeforeUnloadMessage' is not null
	When a beforeunload dialog appears, store its message in variable 'dismissedBeforeUnloadMessage' and dismiss it
	And the element '#beforeUnloadDialogButton' is 'LEFT CLICKED'
	Then the value of variable 'dismissedBeforeUnloadMessage' is not null
