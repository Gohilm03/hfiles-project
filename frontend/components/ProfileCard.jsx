"use client";
import { useState, useEffect } from "react";

export default function ProfileCard({ user }) {
  const [data, setData] = useState({ email: "", phone: "", gender: "" });
  const [imgFile, setImgFile] = useState(null);

  useEffect(()=>{ loadProfile(); }, []);

  async function loadProfile(){
    const res = await fetch(`http://localhost:5000/api/profile/${user.id}`);
    if (res.ok) setData(await res.json());
  }

  async function save(e){
    e.preventDefault();
    const form = new FormData();
    form.append("userId", user.id);
    form.append("email", data.email || "");
    form.append("gender", data.gender || "");
    form.append("phone", data.phone || "");
    if (imgFile) form.append("profileImage", imgFile);

    const res = await fetch("http://localhost:5000/api/profile/update", { method: "POST", body: form });
    if (res.ok) { alert("Saved"); loadProfile(); } else alert("Save failed");
  }

  return (
    <div className="bg-white p-4 rounded shadow">
      <h3 className="font-bold mb-2">Profile</h3>
      <form onSubmit={save}>
        <input className="input" value={data.email || ""} onChange={e=>setData({...data, email:e.target.value})} />
        <input className="input" value={data.phone || ""} onChange={e=>setData({...data, phone:e.target.value})} />
        <select className="input" value={data.gender || "Male"} onChange={e=>setData({...data, gender:e.target.value})}>
          <option>Male</option><option>Female</option>
        </select>
        <input type="file" accept="image/*" onChange={e=>setImgFile(e.target.files[0])} />
        <button className="btn">Save</button>
      </form>
    </div>
  );
}
