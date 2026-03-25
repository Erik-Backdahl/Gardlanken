FROM python:3.14-alpine
WORKDIR /api
copy requirements.txt .
RUN pip install -r requirements.txt
