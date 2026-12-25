import { useNavigate } from "react-router-dom";

const Unauthorized = () => {
  const navigate = useNavigate();

  return (
    <div style={{ textAlign: "center", marginTop: "100px" }}>
      <h1>401</h1>
      <h2>Unauthorized Access!</h2>

      <p>
        You are not authorized to access this page.
        Please login to continue.
      </p>

     <button onClick={() => navigate("/login")}>
        Go to Login
      </button>
    </div>
  );
};

export default Unauthorized;