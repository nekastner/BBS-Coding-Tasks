Design and implement a program that calculates the braking distance of cars for\
various speeds. I.e., after starting the program, the user must first\
enter the number of speeds (1 to n). Then, for each\
braking distance to be calculated, the speed is requested. The input of the data and the\
calculation of the data take place one after the other.

Formula for the braking distance: s_b = (v_0 * v_0) / (2 * a)\
Braking deceleration a is, for example, 8 m/s² on a dry road surface.\
For example:\
Input number of speeds: 2 (can be 1 to n)\
Input 1: Speed 1: 30\
Input 2: Speed 2: 60\
Output:\
Braking distance at speed 30 km/h: xxx m\
Braking distance at speed 60 km/h: xxx m\
Format the output to two decimal places.

**Note:** To output the character `\` in `km\h` on the screen, the escape character `\` must be\
specified in the parameter of Console.WriteLine, i.e. `\` must be written twice,\
since `\` is a control character. `\n`, for example, means new line, or `\t` tab.
