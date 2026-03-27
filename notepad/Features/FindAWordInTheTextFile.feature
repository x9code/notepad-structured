Feature: Find the word
Scenario: Verify the user is able to find the word from text field
	When the user open text file as "C:\Users\320314706\my\text\morning.txt"
	And the user opens the find window
	And the user searches for the text "everyone"
	Then the user verifies the text is highlighted successfully 