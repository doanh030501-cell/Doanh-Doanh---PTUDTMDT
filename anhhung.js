const heroName = "Đoàn Doanh Doanh";
const mssv = "33241026149";

document.write(
    "Tôi tên là " + heroName +
    " - MSSV: " + mssv +
    " sẽ quyết tâm trở thành 1 anh hùng JS"
);

let level = 1;
let xp = 0;
let skillPoints = 5;

level++;
xp = 150 * (level - 1) + 200;
skillPoints = skillPoints + xp / 10;

document.write("<br>" + heroName + " sẽ là Anh hùng JavaScript");
document.write("<br>Cấp độ hiện tại của bạn là " + level);

let strength = 0.6 * skillPoints + 0.1 * xp;
let agility = 0.2 * skillPoints + 0.2 * xp;
let intel = 0.2 * skillPoints + 10 * level;

document.write("<br>Chỉ số strength của bạn là " + strength);
document.write("<br>Level Up! Chúc mừng bạn đã lên cấp 3! XP +200");
xp += 200;

const tenNhap = prompt("Bạn tên gì?", "");
if (tenNhap !== null && tenNhap.trim() === heroName) {
    alert("Chính xác! Bạn có trí nhớ rất tốt! INTEL +5!");
    console.log("Chính xác! Bạn có trí nhớ rất tốt! INTEL +5!");
    intel += 5;
} else {
    alert("Tệ thật! Tên chính mình mà không nhớ sao?! INTEL -5!");
    console.log("Tệ thật! Tên chính mình mà không nhớ sao?! INTEL -5!");
    intel -= 5;
}

let luachon = prompt("Bạn muốn chọn phân cấp nào? a: Chiến Binh | b: Sát Thủ | c: Thợ Săn");
let phancap = "";
if (luachon !== null) {
    luachon = luachon.trim().toLowerCase();
}

switch (luachon) {
    case "a":
        phancap = "Chiến Binh";
        strength += 15;
        agility -= 10;
        intel -= 5;
        break;
    case "b":
        phancap = "Sát Thủ";
        strength += 15;
        agility += 10;
        intel -= 5;
        break;
    case "c":
        phancap = "Thợ Săn";
        strength += 15;
        agility -= 15;
        break;
    default:
        phancap = "Chưa chọn";
        alert("Lựa chọn không hợp lệ. Bạn chưa nhận phân cấp.");
}

document.write("<br>Phân cấp: " + phancap);
document.write("<br>Level Up! Chúc mừng bạn đã lên cấp 4! XP +700");
xp += 700;
/*========================================================
Trước khi vào trận chiến, cần xem lại các chỉ số của bạn
và xem xét các thông tin của đối thủ.
========================================================*/
level = 5; // Đảm bảo bạn sẽ ở cấp độ 5
let health = level + 100; // Khi lượng máu <= 0 thì bạn sẽ chết
console.log(strength); // Quyết định mức sát thương
console.log(agility); // Quyết định xác suất né đòn
console.log(intel); // Quyết định xác suất chí mạng
/*========================================================
Rồng Già
——–
Chậm chạp và yếu ớt hơn so với đồng loại, nhưng vẫn rất
nguy hiểm với khả năng phun lửa có thể gây sát thương chí
mạng rất cao
========================================================*/
let dragonHealth = 600;
const dragonStr = 100;
const dragonAgi = 15;
const dragonInt = 80;

let gameContinue = true;
while (gameContinue) {
    // Anh hùng tấn công!
    const heroHit = Math.random() * 100 > dragonAgi;
    if (heroHit) {
        dragonHealth -= strength;
        alert("TRẢM LONG! Bạn gây sát thương " + strength + " điểm cho Rồng!");

        const heroCritical = Math.random() * 100 < intel;
        if (heroCritical) {
            dragonHealth -= strength * 2;
            alert("CHÍ MẠNG! Bạn gây sát thương chí mạng thêm " + (strength * 2) + " điểm cho Rồng!");
        }
    } else {
        alert("XÍ HỤT! Rồng đã lượn tránh được đòn tấn công của Bạn!");
    }

    if (dragonHealth <= 0) {
        gameContinue = false;
        alert("CHIẾN THẮNG!!! Chúc mừng bạn đã chiến thắng!!!");
        break;
    }

    // Rồng tấn công!
    const dragonHit = Math.random() * 100 > agility;
    if (dragonHit) {
        health -= dragonStr;
        alert("HỎA CẦU! Rồng gây sát thương " + dragonStr + " điểm cho Bạn!");

        const dragonCritical = Math.random() * 100 < dragonInt;
        if (dragonCritical) {
            health -= dragonStr * 2;
            alert("CHÍ MẠNG! Rồng gây sát thương chí mạng thêm " + (dragonStr * 2) + " điểm cho Bạn!");
        }
    } else {
        alert("XÍ HỤT! Bạn đã tránh được đòn tấn công từ Rồng!");
    }

    // Kiểm tra xem Anh Hùng có bị nướng?!
    if (health <= 0) {
        gameContinue = false;
        alert("THẤT BẠI!!! Chúc mừng bạn đã có tên trên menu món tối của Rồng: Hiệp sĩ nướng lá lốt!");
    }
}