# InfoTrack
InfoTrack Assignment

I suggest running it without a debugger, as navigating to external sources such us the website of a solicitor, triggers brekapoints is VS.

Steps for setup:
1) Multi project start up
<img width="302" height="145" alt="image" src="https://github.com/user-attachments/assets/81e3e57c-df8f-4ddc-af41-d57911dfcc98" />

<img width="918" height="577" alt="image" src="https://github.com/user-attachments/assets/4a932bdf-5d7c-4ad9-9a5c-a0e2d93222dc" />

2) Start without debugging to avoid breakpoints form outside sources.
<img width="270" height="64" alt="image" src="https://github.com/user-attachments/assets/5645c6f1-df05-4976-a35d-2e6c55111a4e" />




Some Notes:
1) Could have used Blazor server, safer in aspect of code visibility, scraper would not need an API since it would be requested via a server
2) Could also introduce both DALs and DTOs along with mappers to map only necessary properties
3) Used Blazor WASM for front End
4) Using In-Memory database
5) Can do much better job UI wise, but requires more time and effort.
6) The ResponseObject used in the UI could have been used throughout the API too, but chose to keep it clean for the sake of the demo.

Difficulties faced:
1) Never scraped a website before, getting it to work was a pain but fun :D
2) Regex seemed to be the most efficient way to target the required html elements. Not proficient with it.
3) Wasted 20 minutes to setup my CORS as I was allowing the http instead the https port my app was running on. 😅

Sorry for any spelling mistakes. :)
