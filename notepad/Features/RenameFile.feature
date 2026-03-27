Feature: Rename file
Scenario: Verify the user is able to rename the file
	When the user open text file as "C:\Users\320314706\my\text\Hello.txt"
	And user enters text "i am deepak and at Philips" on the textfield
	And the user clicks save_as
	And user renames the file as "bye.txt"
	And user clicks on save_button in home page
	Then the user verifies the file name changed successfully