# Завдання 5: Azure SQL Database + Web API

## Посилання

- **API** — http://task5webapi-env.eba-3sajimxn.eu-north-1.elasticbeanstalk.com
- **Swagger UI** — http://task5webapi-env.eba-3sajimxn.eu-north-1.elasticbeanstalk.com/swagger/index.html

### Зміни до восьмого завдання 
До ASP.NET Core Web API додано інтеграцію із власним NLP-сервісом,
розгорнутим на AWS EC2. Сервіс визначає тональність англомовного тексту
та вилучає ключові слова й фрази.
### Використані технології
- ASP.NET Core Web API (.NET 10) --- основний вебзастосунок.
- Entity Framework Core та Microsoft SQL Server --- наявні
  CRUD-операції зі студентами.
- Python 3, FastAPI, Uvicorn --- NLP API.
- TextBlob --- визначення тональності тексту.
- YAKE --- вилучення ключових слів і фраз.
- AWS EC2 та Nginx --- розміщення NLP-сервісу й маршрутизація
  запитів.
- AWS Elastic Beanstalk --- розгортання ASP.NET Core Web API.



