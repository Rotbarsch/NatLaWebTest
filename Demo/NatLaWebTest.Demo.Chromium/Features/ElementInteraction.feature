Feature: Element interaction

Background:
	Given the browser is prepared
	When the browser navigates to '$(testPage)'

Scenario: Interact with every input type on the test page
	# Text input
	When the value 'Hello from a text input' is entered into the element '#textInput'
	Then the element '#textState' has inner text 'Hello from a text input'
	When the element '#textInput' is cleared
	Then the element '#textState' has inner text 'Empty'

	# Search input
	When the value 'playwright bindings' is entered into the element '#searchInput'
	Then the element '#searchState' has inner text 'playwright bindings'

	# Email input
	When the value 'tester@example.com' is entered into the element '#emailInput'
	Then the element '#emailState' has inner text 'tester@example.com'

	# Password input
	When the value 'secret123' is entered into the element '#passwordInput'
	Then the element '#passwordState' has inner text '9 characters entered'

	# Telephone input
	When the value '+49 123 456789' is entered into the element '#telInput'
	Then the element '#telState' has inner text '+49 123 456789'

	# URL input
	When the value 'https://example.com' is entered into the element '#urlInput'
	Then the element '#urlState' has inner text 'https://example.com'

	# Number input
	When the value '42' is entered into the element '#numberInput'
	Then the element '#numberState' has inner text '42'

	# Range input
	When the value '70' is entered into the element '#rangeInput'
	Then the element '#rangeState' has inner text '70'

	# Checkbox input
	When the element '#checkInput' is checked
	Then the element '#checkState' has inner text 'Checked'
	And the element '#checkInput' is checked
	When the element '#checkInput' is unchecked
	Then the element '#checkState' has inner text 'Unchecked'
	And the element '#checkInput' is not checked

	# Radio input
	When the element 'input[name="radioChoice"][value="Beta"]' is checked
	Then the element '#radioState' has inner text 'Beta'
	And the element 'input[name="radioChoice"][value="Beta"]' is checked

	# Single select input
	When the item 'Option B' is selected in element '#selectInput'
	Then the element '#selectState' has inner text 'Option B'

	# Multiple select input
	When the item 'Green' is selected in element '#multiSelect'
	Then the element '#multiSelectState' has inner text 'Green'
	When the following items are selected in element '#multiSelect'
		| Item Name |
		| Red       |
		| Blue      |
	Then the element '#multiSelectState' has inner text 'Red, Blue'

	# Date input
	When the value '2026-12-13' is entered into the element '#dateInput'
	Then the element '#dateState' has inner text '2026-12-13'

	# Time input
	When the value '14:30' is entered into the element '#timeInput'
	Then the element '#timeState' has inner text '14:30'

	# Datetime-local input
	When the value '2026-12-13T14:30' is entered into the element '#dateTimeInput'
	Then the element '#dateTimeState' has inner text '2026-12-13T14:30'

	# Month input
	When the value '2026-12' is entered into the element '#monthInput'
	Then the element '#monthState' has inner text '2026-12'

	# Week input
	When the value '2026-W50' is entered into the element '#weekInput'
	Then the element '#weekState' has inner text '2026-W50'

	# Color input
	When the value '#ff0000' is entered into the element '#colorInput'
	Then the element '#colorState' has inner text '#FF0000'

	# File input
	When the file 'reqnroll.json' is selected in element '#fileInput'
	Then the element '#fileState' has inner text 'reqnroll.json'

	# Multiple-file input
	When the following files are selected in element '#filesInput'
		| File Name               |
		| rotbarsch.reqnroll.json |
		| reqnroll.json           |
	Then the element '#filesState' has inner text '2 file(s): rotbarsch.reqnroll.json, reqnroll.json'

	# Textarea
	When the value 'A longer message in the textarea' is entered into the element '#textareaInput'
	Then the element '#textareaState' has inner text 'A longer message in the textarea'
	When the following value is entered into the element '#textareaInput':
		"""
		First line of the textarea
		Second line of the textarea
		"""
	Then the element '#textareaState' has the following inner text:
		"""
		First line of the textarea
		Second line of the textarea
		"""

Scenario: Focus an element
	When the element '#focusInput' is focused
	Then the element '#focusState' has inner text 'Focused'
	When the element '#textInput' is focused
	Then the element '#focusState' has inner text 'Blurred'

Scenario: Hover over an element
	When the element '#actionButton' is hovered on
	And the value of CSS rule 'background-color' of element '#actionButton' is stored in variable 'hoverColor'
	Then the value of variable 'hoverColor' equals 'rgb(25, 71, 159)'
	When the element '#actionButton' is hovered on for '0.25' seconds
	And the value of CSS rule 'background-color' of element '#actionButton' is stored in variable 'timedHoverColor'
	Then the value of variable 'timedHoverColor' equals 'rgb(25, 71, 159)'
