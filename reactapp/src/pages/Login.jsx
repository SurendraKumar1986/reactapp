
import React, { useState } from "react";

const Login = () => {
  const [showPassword, setShowPassword] = useState(false);

  const handleSubmit = (e) => {
    e.preventDefault();

    const formData = new FormData(e.target);
    const data = Object.fromEntries(formData.entries());

    console.log("Login Data:", data);
  };

  return (
    <div className="container-fluid min-vh-100 d-flex align-items-center justify-content-center bg-light py-4">

      <div className="row w-100 justify-content-center">

        <div className="col-12 col-sm-10 col-md-8 col-lg-5 col-xl-4 col-xxl-3">

          <div className="card shadow border-0 rounded-3">

            {/* Header */}
            <div className="card-header bg-primary text-white text-center py-3">
              <h4 className="mb-1">Welcome Back!</h4>
              <small>Login to your account</small>
            </div>

            {/* Body */}
            <div className="card-body p-4">

              <form onSubmit={handleSubmit}>

                {/* Email */}
                <div className="mb-3">
                  <label className="form-label fw-semibold">
                    Email Address *
                  </label>

                  <input
                    type="email"
                    name="email"
                    className="form-control"
                    placeholder="Enter email address"
                    autoComplete="username"
                    required
                  />
                </div>

                {/* Password */}
                <div className="mb-3">
                  <label className="form-label fw-semibold">
                    Password *
                  </label>

                  <div className="input-group">
                    <input
                      type={showPassword ? "text" : "password"}
                      name="password"
                      className="form-control"
                      placeholder="Enter password"
                      autoComplete="current-password"
                      minLength="8"
                      required
                    />

                    <button
                      type="button"
                      className="btn btn-outline-secondary"
                      onClick={() => setShowPassword(!showPassword)}
                    >
                      {showPassword ? "Hide" : "Show"}
                    </button>
                  </div>
                </div>

                {/* Remember Me & Forgot Password */}
                <div className="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">

                  <div className="form-check">
                    <input
                      type="checkbox"
                      className="form-check-input"
                      id="rememberMe"
                      name="rememberMe"
                    />
                    <label
                      className="form-check-label"
                      htmlFor="rememberMe"
                    >
                      Remember me
                    </label>
                  </div>

                  <a href="/forgot-password" className="text-decoration-none">
                    Forgot Password?
                  </a>

                </div>

                {/* Login Button */}
            <div className="d-flex gap-2 mb-3">
  <button type="submit" className="btn btn-primary btn-lg flex-fill">
    Login
  </button>

  <button type="reset" className="btn btn-outline-secondary btn-lg flex-fill">
    Reset
  </button>
</div>

                <hr />

                {/* Register */}
                <div className="text-center">
                  <span>Don't have an account? </span>
                  <a href="/register" className="text-decoration-none fw-semibold">
                    Register
                  </a>
                </div>

              </form>
            </div>

          </div>

        </div>
      </div>
    </div>
  );
};

export default Login;
