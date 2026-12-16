Feature: Element dragging

Background:
	Given the browser is prepared
	When the browser navigates to '$(testPage)'

Scenario: Drag an element onto another element
	When the element '#dragSource' is dragged onto element '#dragTarget'
	Then the element '#dragState' has inner text 'dragSource dropped on dragTarget'

Scenario: Drag an element to viewport coordinates
	When the element '#dragSource' is dragged to coordinates '100', '100'
	Then the element '#dragState' has inner text 'dragSource dropped on page'
	And the element '#dragCoordinatesState' has inner text '100, 100'
