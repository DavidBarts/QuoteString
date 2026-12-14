##################
QuoteString README
##################

Introduction
============

Suppose you want to print a string to standard output or a log file. Suppose
the string might contain unprintable characters, or characters that are
ambiguous (how do you tell the difference between a non-breaking space and a
regular space). Suppose you don't want such situations to create confusing
output.

Golang has the ``%q`` format sequence. Python has the ``repr`` built in and
the ``!r`` format modifier. C# has… nothing analogous, so far as I have been
able to find. This package solves that deficiency. It is super-simple, yet I
find myself using it frequently, so figured others might find it useful as
well. Hopefully it will lead to better error messages.

Why This is Needed
==================

Suppose you cannot open a file, and you want to print an error message
to this effect. To avoid ambiguity, you want to print the name of the file
you cannot open. So you do something like::
    
    Console.Error.Writeline($"ERROR: unable to open {fileName}");
    
Then suppose you accidentally set something to an empty string in the config
file, and that empty string gets passed to ``File.Open``. Your error message
now prints as simply::
    
    ERROR: unable to open
    
Not very helpful. Or suppose your input file is called ``Input File.txt``
and you try to open a file whose name has a tab or a non-breaking space
character instead of a standard space character. From looking at the error
message, you won't be able to tell if the problem is just an extra space
character or two, or the wrong character entirely. And if the spacing works
out just right, that tab character might print out as just a single space.
Now your message is claiming to not open a file that you can see exists!

It would be far more user friendly to print or log things like::
    
    ERROR: unable to open ""
    ERROR: unable to open "Input\tFile.txt"
    ERROR: unable to open "Input\u00A0File.txt"
    
This is my prime motive for writing this package.

What This Does
==============

It simply defines an single extension method, ``Quote``, on the ``System.String``
type. Use it thus::
    
    Console.Error.Writeline($"ERROR: unable to open {fileName.Quote()}");

Design Philosophy
=================

#. Produce output that is as concise as possible. If one exists, use a
   two-character sequence like ``\t`` in preference to ``\u0009`` or worse
   yet ``\U00000009``.
#. Produce output that could be used as a legal string constant in C#
   source.
#. Be completely unambiguous. Carriage return, newline, and tab all have
   a place in printable text files. They can also result in confusing or
   ambiguous output. Any spacing character other than the standard space
   character, Unicode code point U+0020, is printed in escaped form.
#. Be robust. Control character, unassigned, and private-use code points
   will always be printed in escaped form.
