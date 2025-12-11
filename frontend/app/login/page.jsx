"use client";
import { useState } from "react";
import { useRouter } from "next/navigation";

export default function Login() {
  const router = useRouter();
  const [email,setEmail] = useState("");
  const [password,setPassword] = useState("");

  const submit = async (e) => {
    e.preventDefault();
    const res = await fetch("http://localhost:5000/api/auth/login", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ email, password })
    });
    if (!res.ok) return alert("Invalid");
    const d = await res.json();
    localStorage.setItem("hfiles_user", JSON.stringify(d.user));
    router.push("/dashboard");
  };

  return (
    <div className="max-w-md mx-auto bg-white p-6 rounded shadow">
      <h2 className="text-xl font-bold mb-4">Login</h2>
      <form onSubmit={submit}>
        <input className="input" placeholder="Email" onChange={e=>setEmail(e.target.value)} />
        <input className="input" type="password" placeholder="Password" onChange={e=>setPassword(e.target.value)} />
        <button className="btn">Login</button>
      </form>
    </div>
  );
}
