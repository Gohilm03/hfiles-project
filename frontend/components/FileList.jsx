"use client";
import { useEffect, useState } from "react";

export default function FileList({ user }) {
  const [files, setFiles] = useState([]);
  useEffect(()=> { load(); }, []);
  async function load(){
    const res = await fetch(`http://localhost:5000/api/file/list/${user.id}`);
    if (res.ok) setFiles(await res.json());
  }
  async function del(id){
    if (!confirm("Delete file?")) return;
    const res = await fetch(`http://localhost:5000/api/file/delete/${id}`, { method: "DELETE" });
    if (res.ok) load();
  }

  return (
    <div className="bg-white p-4 rounded shadow">
      <h3 className="font-bold mb-2">Uploaded files</h3>
      <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
        {files.map(f => (
          <div key={f.id} className="border p-3 rounded">
            <div className="font-semibold">{f.fileName}</div>
            <div className="text-sm text-gray-500">{f.fileType}</div>
            <div className="mt-2 flex gap-2">
              <a className="bg-gray-200 px-2 py-1 rounded" href={`http://localhost:5000${f.filePath}`} target="_blank">View</a>
              <button className="bg-red-500 text-white px-2 py-1 rounded" onClick={()=>del(f.id)}>Delete</button>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}
