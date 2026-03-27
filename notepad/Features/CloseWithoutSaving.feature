Feature: close without saving
Scenario: verify the user can close the file without saving
	When the user enters text "Hello, temporary" on the text field
	And the user clicks cross icon to close the file
	Then the user verifies the save alert is displayed successsfully