import "../styles/globals.css";

export const metadata = { title: "HFiles Dashboard" };

export default function RootLayout({ children }) {
  return (
    <html>
      <body className="bg-gray-100 min-h-screen">
        <header className="bg-white shadow-sm p-4">
          <div className="max-w-5xl mx-auto flex justify-between">
            <div className="font-bold text-lg">HFiles</div>
            <nav className="flex gap-4">
              <a href="/" className="text-sm">Home</a>
              <a href="/signup" className="text-sm">Sign Up</a>
              <a href="/login" className="text-sm">Login</a>
            </nav>
          </div>
        </header>

        <main className="max-w-5xl mx-auto py-6 px-4">
          {children}
        </main>
      </body>
    </html>
  );
}
