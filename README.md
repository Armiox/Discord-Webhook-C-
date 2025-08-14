As of this version you'll need to put a "token.txt" (for to webhook token) file and a "value.txt" (for the mesage it need to send) file in the same directory as the .exe when compiling the code for it to work. Also, when testing it in VSCode you'll need them in the .cs directory too.

To be transparent, I'm not a C# dev and my main language is some JavaScript so I used ChatGPT to help me do the base of the code since I was struggling very hard. I edited it for my needs by adding System.Text.Json and reading external files for the token and message since it's what I needed.

I made this because every other C# program I found were either too complex for my needs and understandings of C# or too old to work.

I'm not sure if the licence I choose is the good one but you can do pretty much what you want with this I think.
