from fastapi import FastAPI
from pydantic import BaseModel
import time

# Initialize the FastAPI app
app = FastAPI()

# Define the exact data structure we expect from C# (Data Validation)
class JobRequest(BaseModel):
    JobId: str
    Data: str
    
@app.get("/")
def read_root():
    return {"message": "Python Microservice is Online"}

# Create a POST endpoint that listens at http://127.0.0.1:8000/process
@app.post("/process")
def process_job(payload: JobRequest):
    print(f"\n[Python API] Received Job {payload.JobId} via HTTP network call!")
    print(f"[Python API] Raw input payload: {payload.Data}")
    
    # Simulate our heavy processing 
    time.sleep(2)
    processed_output = f"PYTHON_NETWORK_PROCESSED: {payload.Data.upper()}"
    
    print(f"[Python API] Job {payload.JobId} successfully computed.")
    
    # Return this JSON object straight back over the network to C#
    return {
        "JobId": payload.JobId,
        "Status": "Completed",
        "Result": processed_output
    }