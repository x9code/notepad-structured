Feature: Create and Save a file
 
Scenario Outline: Verify user can create and save file
 
		 When user clicks on new
		 And user enters on TextEditor in home page as "<text>"
		 And user clicks on file_menu in home page
		 And user clicks on save_as
		 And user enters FilenameTextBox in home page as "<filename>"
		 And user clicks on save_button in home page
		Then user verifies file is saved successfully
 
	Examples: 
	| text | filename |
	| Hello everyone| C:\Users\320314706\my\text\Hello.txt |
	| Good afternoon | C:\Users\320314706\my\text\afternoon.txt |