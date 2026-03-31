    using Microsoft.ML;
    using System.IO;

    public class MLService
    {
        private readonly string modelPath = Path.Combine(Directory.GetCurrentDirectory(), "model.zip");
        private readonly string dataPath = Path.Combine(Directory.GetCurrentDirectory(), "data.csv");

        public void EnsureModel()
        {
            if (!File.Exists(modelPath))
            {
                TrainModel();
            }
        }

        public void TrainModel()
        {
            var context = new MLContext();

            var data = context.Data.LoadFromTextFile<SentimentData>(
                path: dataPath,
                hasHeader: true,
                separatorChar: ',');

            var pipeline = context.Transforms.Text.FeaturizeText("Features", nameof(SentimentData.Text))
                .Append(context.BinaryClassification.Trainers.SdcaLogisticRegression());

            var model = pipeline.Fit(data);

            context.Model.Save(model, data.Schema, modelPath);
        }

        public string Predict(string text)
        {
            var context = new MLContext();

            var model = context.Model.Load(modelPath, out var schema);

            var engine = context.Model.CreatePredictionEngine<SentimentData, SentimentPrediction>(model);

            var result = engine.Predict(new SentimentData
            {
                Text = text
            });

            return result.Prediction ? "Positive 😊" : "Negative 😡";
        }
    }
