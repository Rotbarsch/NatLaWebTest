Feature: Downloads

Background:
	Given the browser is prepared
	When the browser navigates to '$(testPage)'

Scenario: Download and save a file
	When the element '#downloadTextFile' is 'LEFT CLICKED'
	Then download of file 'download-sample.txt' started
	When the download of file 'download-sample.txt' is saved to 'download-sample.txt'

Scenario: Cancel a download
	When the element '#cancelTextFile' is 'LEFT CLICKED'
	Then download of file 'cancel-sample.txt' started
	When the download of file 'cancel-sample.txt' is canceled
