document.addEventListener("DOMContentLoaded", function () {
    const navbar = document.querySelector(".navbar");
    const menuBtn = document.querySelector(".menu-btn");
    const menu = document.querySelector(".navbar .menu");
  
    // Sticky navbar on scroll
    window.addEventListener("scroll", function () {
      navbar.classList.toggle("sticky", window.scrollY > 50);
    });
  
    // Toggle menu on click
    menuBtn.addEventListener("click", function () {
      menu.classList.toggle("active");

      if (menu.classList.contains("active")) {
    menuBtn.textContent = "✖";
  } else {
    menuBtn.textContent = "≡";
  }
   
      document.querySelectorAll('.menu a').forEach(link => {
  link.addEventListener('click', function () {
    menu.classList.remove('active');
    menuBtn.textContent = "≡";
    });
  });
})});