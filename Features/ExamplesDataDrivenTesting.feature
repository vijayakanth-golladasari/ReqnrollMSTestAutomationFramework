Feature: Examples Data Driven Testing

Search in the youtube

@Testers
Scenario Outline:  Examples Data Driven Testing
	Given Open the browser
	When Enter the URL
	Then Search with <searchKey>
	Examples: 
	| searchKey       |
	| @VJ_Motivations |
	| selenium        |
