Feature: Keyboard interaction

Background:
	Given the browser is prepared
	When the browser navigates to '$(testPage)'

Scenario: Type text and press a key
	When the element '#keyboardInput' is 'LEFT CLICKED'
	And the 'Typed with the keyboard' is typed via keyboard:
	Then the element '#keyboardInputState' has inner text 'Typed with the keyboard'
	When the 'Enter' key is pressed on the keyboard
	Then the element '#keyboardKeyState' has inner text 'Enter'

Scenario: Type multiline text and press multiple keys
	When the element '#keyboardTextarea' is 'LEFT CLICKED'
	And the following is typed via keyboard:
		"""
		First keyboard line
		Second keyboard line
		"""
	Then the element '#keyboardTextareaState' has the following inner text:
		"""
		First keyboard line
		Second keyboard line
		"""
	When the element '#keyboardInput' is 'LEFT CLICKED'
	And the 'Replace this text' is typed via keyboard:
	Then the element '#keyboardInputState' has inner text 'Replace this text'
	When the 'Control+A' keys are pressed on the keyboard
	Then the element '#keyboardKeyState' has inner text 'CTRL + A'
	When the 'Replacement text' is typed via keyboard:
	Then the element '#keyboardInputState' has inner text 'Replacement text'
