Feature: Element state bindings

Background:
	Given the browser is prepared
	When the browser navigates to '$(testPage)'

Scenario: Store element state in variables
	# Inner text
	When the inner text of element '#textState' is stored in variable 'innerText'
	Then the value of variable 'innerText' equals 'Empty'

	# Inner HTML
	When the inner HTML of element '#demoForm' is stored in variable 'innerHtml'
	Then the value of variable 'innerHtml' contains '<section>'

	# Attribute value
	When the value of attribute 'id' of element '#demoForm' is stored in variable 'attributeValue'
	Then the value of variable 'attributeValue' equals 'demoForm'

	# Computed CSS value
	When the value of CSS rule 'display' of element '#actionButton' is stored in variable 'cssValue'
	Then the value of variable 'cssValue' equals 'block'

	# Input value
	When the value 'Element state value' is entered into the element '#textInput'
	When the value of input element '#textInput' is stored in variable 'inputValue'
	Then the value of variable 'inputValue' equals 'Element state value'

	# class
	When the classes of element '#textState' are stored in variable 'classValue'
	Then the value of variable 'classValue' equals 'state changed'

	# bounding box
	When the X Position of element '#boundsFixture' is stored in variable 'elementPositionX'
	And the Y Position of element '#boundsFixture' is stored in variable 'elementPositionY'
	And the width of element '#boundsFixture' is stored in variable 'elementWidth'
	And the height of element '#boundsFixture' is stored in variable 'elementHeight'
	Then the value of variable 'elementPositionX' is not null
	And the value of variable 'elementPositionY' is not null
	And the value of variable 'elementWidth' equals '123'
	And the value of variable 'elementHeight' equals '47'
