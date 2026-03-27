Feature: Search for non-existing text
Scenario: Verify error message appears when user searchs for a non-existing text
	When the user open text file as "C:\Users\320314706\my\text\credentials.txt"
	And the user opens the find window
	And the user searches for the text "hello"
	Then the user the error message is displayed successfully