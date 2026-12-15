### Errors and Warnings

(1) I created a "Class Library" and a "Console App". There is a error when I was trying to run the app: A project with an Output type of Class Library cannot be started directly. 

<img src="note-images/1797374325667.png" alt="1797374325667" style="zoom:50%;" />

The reason is that a "Class Library" is set to the startup project. To solve it, right click an project with `main` method and choose "Set as startup project". 

<img src="note-images/1797374506439.png" alt="1797374506439" style="zoom:50%;" />