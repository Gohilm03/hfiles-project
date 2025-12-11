"use client";
import { useState } from "react";

export default function FileUploadForm({ user }) {
  const [fileType, setFileType] = useState("Lab Report");
  const [fileName, setFileName] = useState("");
  const [file, setFile] = useState(null);

  async function submit(e){
    e.preventDefault();
    if (!file) return alert("Select file");
    const form = new FormData();
    form.append("userId", user.id);
    form.append("fileType", fileType);
    form.append("fileName", fileName || file.name);
    form.append("file", file);

    const res = await fetch("http://localhost:5000/api/file/upload", { method: "POST", body: form });
    if (res.ok) { alert("Uploaded"); window.location.reload(); } else alert("Upload failed");
  }

  return (
    <div className="bg-white p-4 rounded shadow mb-4">
      <h3 className="font-bold mb-2">Upload File</h3>
      <form onSubmit={submit}>
        <select className="input" value={fileType} onChange={e=>setFileType(e.target.value)}>
          <option>Lab Report</option><option>Prescription</option><option>X-Ray</option><option>Blood Report</option><option>MRI Scan</option><option>CT Scan</option>
        </select>
        <input className="input" placeholder="File name" onChange={e=>setFileName(e.target.value)} />
        <input type="file" className="mb-3" onChange={e=>setFile(e.target.files[0])} />
        <button className="btn">Submit</button>
      </form>
    </div>
  );
}
