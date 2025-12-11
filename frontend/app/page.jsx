export default function Home() {
  return (
    <div className="text-center py-28">
      <h1 className="text-4xl font-bold mb-4">HFiles — Mini Medical Dashboard</h1>
      <p className="mb-6">Upload and manage your medical files easily.</p>
      <div className="flex justify-center gap-4">
        <a href="/signup" className="bg-blue-600 text-white px-5 py-2 rounded">Sign Up</a>
        <a href="/login" className="bg-gray-700 text-white px-5 py-2 rounded">Login</a>
      </div>
    </div>
  );
}
