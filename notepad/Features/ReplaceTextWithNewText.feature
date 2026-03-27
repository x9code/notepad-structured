Feature: Replace text
Scenario: Verify the user is able to replace the text
	When the user open text file as "C:\Users\320314706\my\text\bye.txt"
	And the user selects text "philips"
	And the user enters new text "PIC"
	And the user saves the file
	Then the user verifies if the text is replaced successfully