# Please describe the differences between IAAS, PAAS and SAAS and give examples of each in a cloud platform of your choosing?

The three can be thought of in descending order of the scale of the services, where IAAS is very large and broad, and SAAS is just a single application.

### IAAS (Infrastructure as a service)

Renting pieces of physical hardware with a way to interface with them, i.e. Azure VMs, Azure Blob Storage, etc.

Pros: Your organization doesn't have to manage things like server rooms and ways to interface with the hardware.

Cons: Depending on 3rd party to keep data (see: AWS going down and knocking out half the internet for a day).

### PAAS

Places for developers to develop, connect to, and manage software applications and resources, i.e. Azure Functions, App Insights, Service Bus, Azure App Service.

Pros: An easier way for even a single developer to deploy and manage small to large applications with built-in features such as monitoring.

Cons: Learning curve and not as much customization options as developing applications using one's own platform.

### SAAS

Single, highly-specific applications for addressing a single want/need, i.e. Microsoft Office applications.

Pros: Much easier to use a widely-used and supported application such as Outlook than developing an email service yourself.

Cons: Even fewer customization options, dependent on 3rd party for support (they can and will eventually stop supporting the product).
 
# What are the considerations of a build or buy decision when planning and choosing
software?

1. Is the problem that the software would solve widely experienced and addressed? (e.g. file compression, email services) - software for sale (or even free) is likely available.
2. Do you need lots of customization options / is your problem very specific? - More likely to need to build your software.
3. It takes time to build software - if you have more money than time, then buy.
4. Building also comes with maintenance - usually more than expected, especially if the problem changes over time.
5. Is the data you're handling sensitive? - you might be able to buy if you trust the company, but safer to build.
6. Is the software in an area that in which nobody on your team has any expertise? - probably want to buy unless you want to hire new developers or spend the time learning about it
7. Value of buying > cost of paying?
8. Is the buy option well supported? Easy to contact their support team? Or even request features if needed?
 
# What are the foundational elements and considerations when developing a serverless architecture?

Building functions without managing the servers. The functions are event-driven and scale with demand, and since you're paying to not manage the servers, the thing you pay for is usage of the function. An example I have is I built a function in Azure Functions to compete in a Snake game algorithm competition (Battlesnakes). In this Azure Function, I didn't manage any state between function calls. It was hosted on Azure and simply ran whenever the exposed function endpoint was called. The thing I did have to manage was the monthly free Azure credits I had, which each competition consumed a little of.

Pros: It was somewhat easy to develop, after some learning curve to get it up and running. It works well for something of lower demand, and when you don't have to frequently 'wake up' the server / running from cold. It also works well if you don't absolutely depend on it, in case the demand spikes and can cost a lot if you're not careful.

Cons: Slight learning curve. Can be expensive if you have more demand than expected.
 
# Please describe the concept of composition over inheritance 

Composition -> "has-a" relationship. A car "has-a" engine, several wheels, etc.
Inheritance -> "is-a" relationship. A truck "is-a" car, and so is a convertible or an SUV

In a language like C#, a class might be composed of things by defining class-level variables. This is convenient when each class can call on the state of the pieces it's composed of - but not convenient when it needs to initialize the state of these variables.
On the other hand, Inheritance is defined through Interfaces. An interfact defines functions and properties. Every class that inherits one of these interfaces must implement the functions defined on the interface, but then can be used in useful design patterns such as Dependency Injection.

# Describe a design pattern you’ve used in production code. What was the pattern? How did you use it? Given the same problem how would you modify your approach based on your experience?

Server-Side-Rendering. Not only was I using SSR, but I tried my hand at defining the html essentially through C#. This was useful because the data was there and strongly-typed. However, it didn't seem very reactive, I had to restart the app everytime I made changes, and it was overall more awkward to use than a front-end framework. Since then, I've used frameworks such as Typescript+JSX, Angular, or React.
