 Sentiment Analysis Application

 Project Overview

This project is a web-based Sentiment Analysis application developed using ASP.NET Core Razor Pages (.NET 8) and ML.NET. The application analyzes user input text and predicts whether the sentiment is positive or negative based on a trained machine learning model.

The model is trained locally using a dataset and does not depend on any external APIs.



 Features

* Web-based user interface using Razor Pages
* Machine learning model trained using ML.NET
* Real-time sentiment prediction
* Offline functionality (no external API required)
* Docker support for containerized deployment



 Technologies Used

* .NET 8
* ASP.NET Core Razor Pages
* ML.NET
* C#
* Docker



 Project Structure


SentimentAnalysisApp/
│
├── Models/
│   ├── SentimentData.cs
│   └── SentimentPrediction.cs
│
├── Services/
│   └── MLService.cs
│
├── Pages/
│   ├── Index.cshtml
│   └── Index.cshtml.cs
│
├── data.csv
├── Program.cs
├── Dockerfile
└── SentimentAnalysisApp.csproj




 How It Works

1. The application loads a dataset from `data.csv`.
2. A machine learning model is trained using ML.NET.
3. The trained model is saved as `model.zip`.
4. User enters text in the web interface.
5. The model processes the input and returns a prediction.



 Installation and Setup

 Prerequisites

* .NET 8 SDK
* Visual Studio 2022



 Steps to Run Locally

1. Clone the repository:


git clone https://github.com/your-username/SentimentAnalysisApp.git


2. Navigate to the project directory:


cd SentimentAnalysisApp


3. Restore dependencies and run the application:


dotnet run


4. Open the application in a browser:


https://localhost:xxxx




 Docker Setup

 Build Docker Image


docker build -t sentiment-app .


 Run Docker Container


docker run -p 8080:8080 sentiment-app


 Access the Application


http://localhost:8080




 Dataset

The dataset used for training is stored in the `data.csv` file and contains labeled text samples:

* 1 represents positive sentiment
* 0 represents negative sentiment



 Sample Inputs and Outputs

| Input Text          | Output   |
| ------------------- | -------- |
| I love this product | Positive |
| This is terrible    | Negative |
| Excellent work      | Positive |



 Limitations

* Small dataset affects accuracy
* Only supports binary classification
* Cannot handle complex language context



 Future Improvements

* Increase dataset size
* Improve model accuracy
* Add support for neutral sentiment
* Improve user interface
* Deploy to cloud platforms



Author

Shahg
BSCS Student

---

License

This project is for educational purposes only.
