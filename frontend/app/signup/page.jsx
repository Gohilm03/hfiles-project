"use client";
import { useState } from "react";
import { useRouter } from "next/navigation";

export default function Signup() {
  const router = useRouter();
  const [form, setForm] = useState({ fullName: "", email: "", gender: "Male", phone: "", password: "" });

  const submit = async (e) => {
    e.preventDefault();
    const res = await fetch("http://localhost:5000/api/auth/signup", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(form)
    });
    if (res.ok) { alert("Registered"); router.push("/login"); }
    else { alert("Signup failed"); }
  };

  return (
    <div className="max-w-md mx-auto bg-white p-6 rounded shadow">
      <h2 className="text-xl font-bold mb-4">Create account</h2>
      <form onSubmit={submit}>
        <input className="input" placeholder="Full name" onChange={e=>setForm({...form, fullName:e.target.value})} />
        <input className="input" placeholder="Email" onChange={e=>setForm({...form, email:e.target.value})} />
        <select className="input" onChange={e=>setForm({...form, gender:e.target.value})}>
          <option>Male</option><option>Female</option>
        </select>
        <input className="input" placeholder="Phone" onChange={e=>setForm({...form, phone:e.target.value})} />
        <input className="input" type="password" placeholder="Password" onChange={e=>setForm({...form, password:e.target.value})} />
        <button className="btn">Sign Up</button>
      </form>
    </div>
  );
}
