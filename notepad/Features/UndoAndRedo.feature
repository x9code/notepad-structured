Feature: undo and redo
Scenario: Verify the user is able to undo and redo the text
	When the user open text file as "C:\Users\320314706\my\text\morning.txt"
	And the user deletes the text
	And the user performs undo the change
	Then the user verifies the text same as before
	When the user performs redo
	Then the user verifies the text same as before undo