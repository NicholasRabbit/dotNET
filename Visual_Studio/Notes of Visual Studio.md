### Notes of Visual Studio 2022

#### New Solution

(1) Create "New Solution" or not when creating a new project. 

<img src="note-images/1797370227757.png" alt="1797370227757" style="zoom: 33%;" />



(2) Or we can just create a "Blank Solution". Select "Create a new project" and search "solution" in the filter. 

<img src="note-images/1797373475705.png" alt="1797373475705" style="zoom:50%;" />

<img src="note-images/1797373351365.png" alt="1797373351365" style="zoom:50%;" />

#### Break on Conditions

<img src="note-images/1794258703759.png" alt="1794258703759" style="zoom:50%;" />

1. Move the cursor to the break point and then click the "Settings".

   <img src="note-images/1794258799059.png" alt="1794258799059" style="zoom:50%;" />

2. Tick the "Conditions" and set it to `x == 5` or whatever you want. It is as same as the `break` with `if` in GDB. 

   The break pointed is activated only if the `x == 5`, therefore, we don't have to step over manually when `i` is less than 5. 

   

