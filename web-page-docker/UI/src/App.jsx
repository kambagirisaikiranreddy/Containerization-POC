
import React from "react";
import { useEffect, useState } from "react";
const API_BASE = "http://localhost:8080";
export default function App() {
  const [userName, setUserName] = useState("");
  const [amount, setAmount] = useState(100);
  const [imageUrl, setImageUrl] = useState("");
  const [donations, setDonations] = useState([]);
  async function load() {
    const r = await fetch(`${API_BASE}/donations`);
    setDonations(await r.json());
  }
  async function submit(e) {
    e.preventDefault();
    await fetch(`${API_BASE}/donations`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ userName, amount: Number(amount), imageUrl })
    });
    setUserName("");
    setAmount(100);
    setImageUrl("");
    await load();
  }
  useEffect(() => { load(); }, []);
  return (
    <div style={{ fontFamily: "system-ui", padding: 20, maxWidth: 800, margin: "0 auto" }}>
      <h1>Donations</h1>
      <form onSubmit={submit} style={{ display: "grid", gap: 10, marginBottom: 20 }}>
        <input value={userName} onChange={e => setUserName(e.target.value)} placeholder="User name" />
        <input value={amount} onChange={e => setAmount(e.target.value)} type="number" min="1" />
        <input value={imageUrl} onChange={e => setImageUrl(e.target.value)} placeholder="Image URL (optional)" />
        <button type="submit">Donate</button>
      </form>
      <ul style={{ listStyle: "none", padding: 0, display: "grid", gap: 12 }}>
        {donations.map(d => (
          <li key={d.id} style={{ border: "1px solid #ddd", padding: 12, borderRadius: 10 }}>
            <div><b>{d.userName}</b> donated ₹{d.amount}</div>
            {d.imageUrl && (
              <img src={d.imageUrl} alt="donation" style={{ marginTop: 10, maxWidth: "100%", borderRadius: 10 }} />
            )}
            <div style={{ fontSize: 12, opacity: 0.6 }}>{new Date(d.createdAt).toLocaleString()}</div>
          </li>
        ))}
      </ul>
    </div>
  );
}
