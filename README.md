# QuickCompare

Quickly compares two language files. This only works for JSON formatted files, or to be more precise ONLY if the file has a language key string in THEIR OWN LINES, and the format is at least `"key":` for each language key string that has more than or equal to 2 quotation marks per line.

## Where to download?

From the Releases page with a link found on the right hand side of this page.

## How to compile?

Install .NET CLI, and .NET 10 SDK

Clone this repository

Run `dotnet build` on project root

Or alternatively run `dotnet run` to both build and run (or skip building if already built.) You might need this command to run this project in an easier way on Mac and Linux.

## How to use?

After you've downloaded your program, execute the program. This can be done from a terminal as this is a console application.

On Windows, this is done by just double-clicking the .exe file. On Linux, you can do this by going into your terminal, navigating to where the binary is located, but before doing that, probably assign this file as an **Executable** file so that your OS can actually recognize this as an executable binary file, and finally just run `QuickCompare` on your terminal while in that location where the binary is found. On Mac... idk, i never used a mac

When the program prompts you to `Compare original:` you need to enter the full exact path of the **original language file** that got updated by whoever is the developer of whatever project it originates from. In an example case this would be `en_us.json`.

And when the program prompts you to `To which:` you need to enter the full exact path of the **language file that you're working on.** In an example case this would be just your own language file, for example in my case it'd be `tr_tr.json`.

After inputting both, if done correctly, it should list duplicate keys in both files, and then which keys should be added or removed in your own language file. If it says nothing, then your language file is very much good to go!

Finally, the program will tell you `You may press ENTER to quit this application.`, which you may press ENTER which will end the program, or press Alt+F4 to do that too, or press the X on the top right of the window bar, or the red circle, or whatever your OS has for closing an application. I'm not your parent, do whatever you want.
