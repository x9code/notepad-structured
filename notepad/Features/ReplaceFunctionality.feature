Feature: Replace
Scenario: Verify the user is able to replace text
	When the user open text file as "C:\Users\320314706\my\text\replace.txt"
	And the user opens replace window
	And the user enters new replace text "feature"
	And the user saves the file
	Then the user verifies if the text is replaced
