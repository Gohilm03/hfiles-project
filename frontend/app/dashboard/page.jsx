"use client";
import { useEffect, useState } from "react";
import ProfileCard from "../../components/ProfileCard";
import FileUploadForm from "../../components/FileUploadForm";
import FileList from "../../components/FileList";

export default function Dashboard() {
  const [user, setUser] = useState(null);
  useEffect(()=> {
    const u = localStorage.getItem("hfiles_user");
    if (!u) { window.location.href = "/login"; return; }
    setUser(JSON.parse(u));
  }, []);
  if (!user) return <div>Loading...</div>;

  return (
    <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
      <div className="lg:col-span-1">
        <ProfileCard user={user} />
      </div>
      <div className="lg:col-span-2">
        <FileUploadForm user={user} />
        <FileList user={user} />
      </div>
    </div>
  );
}
