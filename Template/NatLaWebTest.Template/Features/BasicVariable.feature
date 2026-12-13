Feature: Basic browser test

Scenario: Open the NatLaWebTest repository
	Given the browser is prepared
	When the browser navigates to 'https://github.com/Rotbarsch/NatLaWebTest'
	And the title of the current page is stored in variable 'pageTitle'
	Then the value of variable 'pageTitle' contains 'NatLaWebTest'
