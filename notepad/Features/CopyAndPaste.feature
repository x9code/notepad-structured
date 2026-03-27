Feature: copy and paste
Scenario: verify user is able to copy and paste
	When user enters text "hello, i'm at Philips"
	And user selects the whole text
	And user copies the text
	And user creates new file 
	And user pastes the text in the new file
	Then user verifies both the texts are same