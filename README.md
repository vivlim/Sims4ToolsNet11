This repo contains s4pe and s4pi, tools for working with The Sims 4's package format. Some existing projects have been modified to target .net framework and modern .net runtimes.

IMPORTANT: This repo's s4pe and type wrappers are built targeting .NET 11 and are *not* compatible with .NET Framework 4.x s4pe wrappers. Don't mix and match them!

You need to have the .net 11 desktop runtime installed to run the apps built in this repo. You can get it here: https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/runtime-desktop-11.0.0-windows-x64-installer

# BatchSmallifier

A wip tool that scans a folder's packages and reports which ones have big textures in them.


# AI usage disclosure

**All** usage is declared in readme files, either here or localized in other projects' readmes. There's a copilot-instructions.md file that enforces this, and also I believe it is important to be transparent about this. For what it's worth, my intent is to do anything important or domain-specific myself because I want these tools to behave correctly because I understood what I was building and put as much of my intention in as possible. It's also just a lot more fun to do myself.

- Build authoring stuff
	- Copilot was used to modernize the .net project build to sdk style and get everything to multi-target both netfx + net11. I've done this by hand a bunch of times and don't want to burn a bunch of time fiddling with csprojs before I can get to the interesting stuff
	- As part of this it also centralized date-based assembly version generation
	- Copilot extended date-based assembly version generation to every project
	- Copilot restored WPF markup and serialized resource builds in legacy projects
	- Copilot retargeted ModelViewer and SDK-style multi-targeted its three local RCOL wrapper dependencies
	- Copilot removed the .NET Framework-incompatible ModelViewer reference from buildAll and replaced StblResource's fixed DLL path with a project reference
	- Copilot aligned ModelViewer's solution configurations with the SDK project's Any CPU platform and enabled building it in each configuration
	- Copilot converted s4pe to SDK-style .NET 11 and SDK-style multi-targeted its local WinForms dependency projects
	- Copilot updated WrapperDealer to skip native DLLs during managed wrapper discovery
	- Copilot traced the checked-in Squish DLLs to their first repository commit and located related public native source
	- Copilot checked OpenPDN history and confirmed it includes the Squish bridge and native build projects
	- Copilot compared the OpenPDN Squish bridge interface with the checked-in wrapper declarations
	- Copilot removed an unsupported .NET Framework networking configuration section that blocked s4pe startup
	- Copilot enabled SDK default item globs across converted projects and changed explicit metadata entries to Update
	- Copilot traced the missing STBL resource handler to its .NET Framework-only project output
	- Copilot converted the resource-wrapper projects and s4pi.Resource.Commons to SDK-style net48/net11 multi-targeting
	- Copilot converted the helper applications and Filetable to SDK-style net48/net11 multi-targeting
	- Copilot removed modal error dialogs from CreateAssemblyVersion
	- Copilot configured s4pe to run as x64 on ARM64 Windows so it can load the x64 Squish native bridge
	- Copilot added a Visual Studio x64 launch profile for s4pe
	- Copilot wired resource handlers into WrapperDealer's project graph and stabilized their date-based assembly identities
	- Copilot moved resource-handler project references from WrapperDealer to s4pe and removed redundant solution build-order entries
- Fixes
	- Copilot restored COBJ parsing for AuralPropertiesVersion 5 by preserving its two-byte field
	- Copilot added ReactiveUI two-way selected-item binding for the BatchSmallifier dimension ComboBox
	- Copilot reviewed the BatchSmallifier selected-dimensions flow and recommended passing scan-specific options to the processor
- CI and releases
	- Copilot added GitHub Actions workflows to build the solution for main pushes and pull requests, upload downloadable s4pe and BatchSmallifier packages, and publish tagged releases
	- Copilot configured supporting projects to avoid duplicate content files when publishing s4pe
	- Copilot measured localized .NET runtime resource DLLs in extracted app packages
	- Copilot configured CI and tagged release packages to require the installed .NET Desktop Runtime


# Original readme text

The original readme text is preserved below.

---

s4pe, based on the s4pi interface library, is an editing tool for the .package format used with [The Sims 4]. This is an open source project based on [s3pi and s3pe]. Documentation on s3pi ([Sims 3 Package Interface]) can be found [here] (http://s3pi.sourceforge.net/); a lot of this is still relevant. 


Current Version
----

[0.4.6-beta] is the most recent version. The latest code can be found in the [develop branch] (https://github.com/s4ptacle/Sims4Tools/tree/develop).

The [repository we forked from] is not being maintained any more. 


Contributors
-----------

Roughly in chronological order -- [full details here] (https://github.com/s4ptacle/Sims4Tools/graphs/contributors)

* Peter Jones - Main author of s3pe/s3pi
* [Rick] - a pioneer in TS4
* [ChaosMageX] - Initial s4p* setup; work on DATA, RIG and GEOM wrappers
* [andrewtavera] - Mesh parts and other help
* [granthes] - Several contributions pre-release and in the early stages
* [snaitf] - Decoding and contributions for CCOL, COBJ, trims as well as bugfixes
* [IngeJones] - a kind lady who doesn't want her name mentioned
* [Kuree] - Maintained the project in 2014 and 2015
* [CmarNYC] - current contributions see [here] (https://github.com/s4ptacle/Sims4Tools/commits/develop?author=cmarNYC)
* [pbox] - current contributions see [here] (https://github.com/s4ptacle/Sims4Tools/commits/develop?author=pboxx)
* [Buzzler] - current contributions see [here] (https://github.com/s4ptacle/Sims4Tools/commits/develop?author=BrutalBuzzler)

Requirements
-------------
* .NET 4.0

Project Setup
-------------
* Visual Studio is currently required. sims4tools.sln is the solution currently in use.

Helper Projects
-------------

Simplified overview how to make a helper tool using s4pi

**Overview**

* A helper is a standalone tool that can open resources as they are exported from a package - long cryptic names and all. At minimum it must be able to be opened by being called from another application (e.g. s4pe) with the filename of the resource as a parameter.  But you can enhance your tool if you wish, so that it can be opened in other ways and used for other roles.
* The interface between s4pe and your app is a .helper text file, which you edit to call your app in the appropriate way and provide with your tool.  The user may have to edit that if they install somewhere you did not forsee.
* The helper should include all library dlls it relies on. It should not rely on finding the dlls that are installed with the user's copy of s4pe. This is so that if the user has an older or newer version of s4pe than the one you had when you wrote your tool, they won't end up with compatibility problems trying to use your tool.  Your tool needs to have access to the version of the dlls YOU compiled it with.
* A helper app can be installed in two different ways.  It can either be totally outside the s4pe folder like any external program, or it can live under the /Helpers folder in s4pe, inside its own subfolder along with its own dlls, with only its .helper textfile directly under /Helpers

**The difference in concept between a helper and a wrapper**

A wrapper should be as dumb as possible and not hide or rearrange any of the data in a resource, even if we do not know what it represents, or if it is stored in a strange order.  A helper on the other hand can display the resource contents in a user-friendly way, prettied up, and bits hidden if they might confuse the user.

**How to make**

*  Download the latest s4pi library.  Unpack into folder somewhere your Visual Studio can access.
*  Begin your C# solution
*  As you need to use any s3pi dll, add it to your solution references.  This will cause it to be added to your solution's bin folder. 
*  Any s4pi dlls in your bin/Release folder should be included with what you publish.  You should not design your tool so it has to use the s4pi dlls in your user's s3pe folder.   
*  Support for writing your .helper file can be found in your installed s4pe/Helpfiles folder, called Helpers.txt

(Peter Jones, updated Jan 15th 2012 by Inge)

-------------
* There is a separate (old) repo for Helper projects, [s4pe-helper]. However, this looks just as abandoned as Kuree's main repo.

How to Contribute
-----------
* Fork the project, modify it, and send us a pull request!

License
----
[GNU General Public License v3] 


Other
----
#### Special thanks:
Without Peter's work on s3pe/s3pi, this project would not exist. His philosophy to share and distribute this as an open source project will be carried on.

[s3pi and s3pe]: http://sourceforge.net/projects/sims3tools/
[Sims 3 Package Interface]: https://sourceforge.net/projects/s3pi/

[Kuree]:https://github.com/Kuree
[ChaosMageX]:https://github.com/ChaosMageX
[andrewtavera]:https://github.com/andrewtavera
[IngeJones]:https://github.com/IngeJones
[Rick]:https://gib.me
[granthes]:https://github.com/granthes
[snaitf]: https://github.com/Snaitf
[s4pe-helper]: https://github.com/Kuree/s4p4-helper
[wiki]:https://github.com/Kuree/s4p4-helper/wiki
[Buzzler]:https://github.com/BrutalBuzzler
[CmarNYC]:https://github.com/cmarNYC
[pbox]:https://github.com/pboxx
[repository we forked from]:https://github.com/Kuree/Sims4Tools
[GNU General Public License v3]:http://www.gnu.org/licenses/gpl-3.0.html
[The Sims 4]:https://en.wikipedia.org/wiki/The_Sims_4
[0.4.3]:https://github.com/s4ptacle/Sims4Tools/releases/tag/0.4.3-release
[0.4.4-beta]:https://github.com/s4ptacle/Sims4Tools/releases/tag/0.4.4-beta

