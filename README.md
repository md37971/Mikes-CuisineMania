# Mike's CuisineMania!

Welcome to **Mike's CuisineMania!** Home of the dishes from several countries, all bundled inside one restaurant! Mike's CuisineMania has hired web developers to develop a website powered by Blazor WebAssembly with C#, HTML/CSS, and JSON from the [TheMealDB](https://www.themealdb.com/) </a> API using the ASP.NET framework. More details about the project are listed below.

To run this web application, follow the instructions listed at [Installation](#installation).


> [!NOTE]
> This website is a fictional website developed to demonstrate my tech skills and is not a real restaurant that you can visit.

# Navigation
- [Mike's CuisineMania!](#mikes-cuisinemania)
  - [Navigation](#navigation)
  - [About](#about)
  - [Features](#features)
  - [Installation](#installation)
  - [Technology Stack](#technology-stack)
  - [Credits](#credits)

# About
This project is a web application that I developed during the Summer 2026 after taking a class called **".Net Application Programming"**, where the class explored on how to program in C# while also learning UI development in Visual Studio using the .NET framework. Then, In the second half of the semester, we transitioned to developing web applications using Blazor Web Assembly. This is where I grasped the idea on what it's like to work in front-end development and back-end development at the same time to create interactive websites, which led my spark of interest in expanding my skills with Blazor WebAssembly and also general front-end and back-end development. I have enjoyed developing my final project for this class, and in the summer, I wanted to continue developing with Blazor WebAssembly and completely remake my final project to expand on what I envisioned, which has led to me creating this project.

<img src="https://raw.githubusercontent.com/md37971/portfolioSite1/refs/heads/main/images/projectPage/restaurant.png">

# Features
- **Fetching via API**: Using the [TheMealDB](https://www.themealdb.com/), the project fetches meals from the API to select 35 random meals and display on the website along with its JSON properties. The code fetches meals upon launch using the ```MealLoadService.cs``` file and stores the contents on a static list.
- **Menu Page**: This is where all of the meals that are selected from the JSON are displayed. Stored using the ```List<Meal>``` and ```List<MealListPage>``` object type lists and iteratively displayed in the page. Additionally, users can also search for meals via their name and filter meals based on the categories associated to each meal.
- **Table Reservation**: Users can use CRUD operations to book table reservations for seating in the restaurant, and each reservation has an ID number to identify reservations. Users can also view additional information of an reservation by selecting ```View Reservation```, which sends the user to another page using WebAssembly's ```NavigationManager``` class to visit the page based on the reservations ID number in the URL.
- **Meal Page**: For each meal item listed in the menu, users can also view more details of each food item containing information such as food category, country origin, ingredients, recipe, etc. Clicking ```View Meal``` sends the user to a separate webpage of the meal item using ```NavigationManager``` class based on the ID number of the meal given from the database to be used in the URL. Users also have the ability to save meals in each Meal page.
- **Saved Meals Page**: Users can save/remove meals in the save meals page that are displayed in a table by clicking ```Save Meal``` to save a meal or ```Unsave Meal``` to unsave a meal. Additionally, users can also search meals via meal name or filter based on the categories associated to each meal.

> [!NOTE]
> Any contents in the webpage that are interacted are not saved after the session is closed or if the user refreshes the page as there is no server side interactivity for this project.
> When the page is refreshed, all reservations, saved meals, etc. will reset and the website will randomly select another batch meals from the API again.

# Installation
### Prerequsites
- Docker is required to run this project locally on your machine. If you do not have Docker installed, please install it first before running the project. You can download Docker from the official website (https://www.docker.com/products/docker-desktop/).
- The ```Dockerfile``` already contains the commands to install the .NET SDK framework; however, if issues persist, you may install the .NET SDK framework manually from the official Microsoft website (https://dotnet.microsoft.com/en-us/download) and download the latest version.


### Instructions
1) Clone / download the repository and access its folder directory through the command prompt stored on your machine.
   - ```cd ../Mikes-CuisineMania-main``` **OR** ```git clone https://github.com/md37971/Mikes-CuisineMania.git```
2) Build and start the application as this will setup the container:
     - ```docker compose up --build```
3) Once the container is built, you'll see a localhost link and a port number (8080) ```http://localhost:8080``` on the command prompt.
4) Paste the link to the browser to run this project and the website will launch on your machine.
5) Once you are done, you can stop the container by pressing ```Ctrl + C``` on the command prompt and then type the following command to remove the container:
   - ```docker compose down```

# Technology Stack

<table>
    <tr>
        <th>Type</th>
        <th>Technology Used</th>
        <th>Description</th>
    </tr>
    <tr>
        <td>Web Framework</td>
        <td>Blazor Web Assembly</td>
        <td>A framework developed by Microsoft for the purpose of creating interactive web applications using C# and the ASP.NET framework.</td>
    </tr>
    <tr>
        <td>Front-End Development</td>
        <td>HTML/CSS & Boostrap</td>
        <td>Used HTML and CSS for styling web pages while also using bootstrap to modify webpage styling and to gather icons.</td>
    </tr>
    <tr>
        <td>Back-end Development</td>
        <td>C#</td>
        <td>Backend logic programmed in C# as part of the .NET framework.</td>
    </tr>
    <tr>
        <td>API/JSON</td>
        <td><a href="https://www.themealdb.com/">TheMealDB</a></td>
        <td>TheMealDB is an open-sourced, free API that contains a database of information of dishes from around the world! The project fetches the API to fetch JSON of each food to display on the website.</td>
    </tr>
    <tr>
        <td>Containerization</td>
        <td>Docker</td>
        <td>Containerization technology used to package and deploy the application to run locally on your machine.</td>
</table>

# Credits
- [TheMealDB](https://www.themealdb.com/): A free, open source API that contains a database of crowd-sourced recipes of meals from all around the world. This is where the project fetches its meals from the API.
- [Pexel](https://www.pexels.com/): A website with a collection of royalty free images to use. Most pictures shown are royalty free and all credit goes to their respective owners.

> [!NOTE]
>This web application fetches information from TheMealDB's API, which is crowd-sourced. Some contents fetched may provide incorrect or missing results in your experience. This web application only fetches what's currently available in the API.